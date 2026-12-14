using GAI.Models;
using System.Data;
using System.Diagnostics;
using GAI.Data;

namespace GAI.Services;

/// <summary>Документы и файлы. Файлы копируются в папку приложения, в БД хранится путь и метаданные.</summary>
public static class DocumentService
{
    private const string Select = @"
SELECT d.DocumentID, d.DocumentTypeID, dt.Name AS DocumentTypeName, d.DocumentStatusID, ds.Name AS StatusName,
       d.OwnerID, d.VehicleID, d.DocumentNumber, d.Series, d.IssuedBy, d.IssuedDate, d.ExpiryDate, d.Notes,
       d.UploadedAt, u.FullName AS UploadedByName,
       o.FullName AS OwnerName,
       CASE WHEN d.VehicleID IS NOT NULL THEN N'Автомобиль' ELSE N'Владелец' END AS DocumentScope,
       (SELECT TOP 1 f.FilePath FROM dbo.DocumentFiles f WHERE f.DocumentID=d.DocumentID ORDER BY f.FileID) AS FilePath,
       (SELECT TOP 1 f.FileName FROM dbo.DocumentFiles f WHERE f.DocumentID=d.DocumentID ORDER BY f.FileID) AS FileName
FROM dbo.Documents d
JOIN dbo.DocumentTypes dt ON dt.DocumentTypeID=d.DocumentTypeID
JOIN dbo.DocumentStatuses ds ON ds.DocumentStatusID=d.DocumentStatusID
LEFT JOIN dbo.Users u ON u.UserID=d.UploadedBy
LEFT JOIN dbo.Owners o ON o.OwnerID=d.OwnerID";

    /// <summary>Документы владельца вместе с документами его автомобилей —
    /// все документы подхватываются автоматически.</summary>
    public static DataTable ForOwner(int ownerId) =>
        Db.Query(Select + @"
WHERE d.OwnerID=@id
   OR d.VehicleID IN (SELECT VehicleID FROM dbo.Vehicles WHERE CurrentOwnerID=@id)
ORDER BY dt.SortOrder", Db.P("@id", ownerId));

    /// <summary>Документы автомобиля вместе с документами его текущего владельца
    /// (паспорт, заверение и т.п.) — подхватываются автоматически.</summary>
    public static DataTable ForVehicle(int vehicleId) =>
        Db.Query(Select + @"
WHERE d.VehicleID=@id
   OR (dt.AppliesToOwner=1
       AND d.OwnerID = (SELECT CurrentOwnerID FROM dbo.Vehicles WHERE VehicleID=@id))
ORDER BY dt.SortOrder", Db.P("@id", vehicleId));

    public static DataTable ForApplication(int applicationId) => Db.Query(Select + @"
JOIN dbo.ApplicationDocuments ad ON ad.DocumentID=d.DocumentID
WHERE ad.ApplicationID=@id ORDER BY dt.SortOrder", Db.P("@id", applicationId));

    public static DataTable Available(int applicationId) => Db.Query(Select + @"
WHERE d.OwnerID = (SELECT OwnerID FROM dbo.Applications WHERE ApplicationID=@id)
   OR d.VehicleID = (SELECT VehicleID FROM dbo.Applications WHERE ApplicationID=@id)
ORDER BY dt.SortOrder", Db.P("@id", applicationId));

    /// <summary>Ранее зарегистрированные документы, которые можно привязать к автомобилю.</summary>
    public static DataTable AvailableForVehicle(int vehicleId) => Db.Query(@"
SELECT d.DocumentID, dt.Name AS DocumentTypeName, d.DocumentNumber, d.Series, d.IssuedDate,
       ISNULL(o.FullName, N'') AS OwnerName, ISNULL(v.RegistrationNumber, N'') AS CurrentVehicle,
       ds.Name AS StatusName, ISNULL(f.FileName, N'') AS FileName
FROM dbo.Documents d
JOIN dbo.DocumentTypes dt ON dt.DocumentTypeID=d.DocumentTypeID
JOIN dbo.DocumentStatuses ds ON ds.DocumentStatusID=d.DocumentStatusID
LEFT JOIN dbo.Owners o ON o.OwnerID=d.OwnerID
LEFT JOIN dbo.Vehicles v ON v.VehicleID=d.VehicleID
OUTER APPLY (SELECT TOP 1 FileName FROM dbo.DocumentFiles f
             WHERE f.DocumentID=d.DocumentID ORDER BY f.FileID) f
WHERE dt.AppliesToVehicle=1 AND (d.VehicleID IS NULL OR d.VehicleID<>@id)
  -- Документы текущего владельца уже подхватываются в карточку автоматически,
  -- поэтому в ручном прикреплении не участвуют.
  AND NOT (dt.AppliesToOwner=1
           AND d.OwnerID = (SELECT CurrentOwnerID FROM dbo.Vehicles WHERE VehicleID=@id))
ORDER BY dt.SortOrder, d.UploadedAt DESC", Db.P("@id", vehicleId));

    public static DataRow Get(int documentId)
    {
        var table = Db.Query(Select + " WHERE d.DocumentID=@id", Db.P("@id", documentId));
        if (table.Rows.Count == 0) throw new InvalidOperationException("Документ не найден.");
        return table.Rows[0];
    }

    public static void Update(int documentId, int documentTypeId, int? ownerId, int? vehicleId, string number,
        string series, string issuedBy, DateTime? issuedDate, DateTime? expiryDate, string notes, string sourceFile)
    {
        var existing = Db.Query("SELECT OwnerID, VehicleID FROM dbo.Documents WHERE DocumentID=@id",
            Db.P("@id", documentId));
        if (existing.Rows.Count == 0) throw new InvalidOperationException("Документ не найден.");

        // Если связь явно не передана, сохраняем текущую: редактирование документа
        // из карточки владельца не должно отвязывать его от автомобиля (и наоборот).
        var row = existing.Rows[0];
        if (ownerId == null && row["OwnerID"] != DBNull.Value) ownerId = Convert.ToInt32(row["OwnerID"]);
        if (vehicleId == null && row["VehicleID"] != DBNull.Value) vehicleId = Convert.ToInt32(row["VehicleID"]);

        if (ownerId == null && vehicleId == null)
            throw new InvalidOperationException("Документ должен быть привязан к владельцу или автомобилю.");

        if (ownerId == null && vehicleId is int vid)
            ownerId = VehicleOwnerId(vid);

        string storedPath = null;
        if (!string.IsNullOrWhiteSpace(sourceFile) && File.Exists(sourceFile))
            storedPath = CopyFile(sourceFile);

        Db.Execute(@"
UPDATE dbo.Documents SET DocumentTypeID=@type, OwnerID=@owner, VehicleID=@vehicle, DocumentNumber=@number,
       Series=@series, IssuedBy=@issuedBy, IssuedDate=@issued, ExpiryDate=@expiry, Notes=@notes
WHERE DocumentID=@id",
            Db.P("@type", documentTypeId),
            Db.P("@owner", (object)ownerId ?? DBNull.Value),
            Db.P("@vehicle", (object)vehicleId ?? DBNull.Value),
            Db.P("@number", Db.ValueOrNull(number)),
            Db.P("@series", Db.ValueOrNull(series)),
            Db.P("@issuedBy", Db.ValueOrNull(issuedBy)),
            Db.P("@issued", (object)issuedDate ?? DBNull.Value),
            Db.P("@expiry", (object)expiryDate ?? DBNull.Value),
            Db.P("@notes", Db.ValueOrNull(notes)),
            Db.P("@id", documentId));

        if (storedPath != null) ReplaceFile(documentId, sourceFile, storedPath);

        AttachToActiveApplications(documentId, ownerId, vehicleId);
        AuditService.Log("DOCUMENT_UPDATED", "Documents", documentId, "Изменён документ: " + number);
    }

    /// <summary>Автоматически подхватывает документ в незакрытые заявления владельца и автомобиля.</summary>
    private static void AttachToActiveApplications(int documentId, int? ownerId, int? vehicleId)
    {
        var added = Db.Execute(@"
INSERT INTO dbo.ApplicationDocuments (ApplicationID, DocumentID)
SELECT a.ApplicationID, @doc
FROM dbo.Applications a
JOIN dbo.ApplicationStatuses s ON s.StatusID=a.StatusID
WHERE s.Code NOT IN (N'APPROVED', N'REJECTED', N'WITHDRAWN')
  AND NOT EXISTS (SELECT 1 FROM dbo.ApplicationDocuments ad
                  WHERE ad.ApplicationID=a.ApplicationID AND ad.DocumentID=@doc)
  AND ((@vehicle IS NOT NULL AND a.VehicleID=@vehicle)
       OR (@owner IS NOT NULL AND a.OwnerID=@owner
           AND EXISTS (SELECT 1 FROM dbo.Documents d
                       JOIN dbo.DocumentTypes dt ON dt.DocumentTypeID=d.DocumentTypeID
                       WHERE d.DocumentID=@doc AND dt.AppliesToOwner=1)))",
            Db.P("@doc", documentId),
            Db.P("@owner", (object)ownerId ?? DBNull.Value),
            Db.P("@vehicle", (object)vehicleId ?? DBNull.Value));

        if (added > 0)
            AuditService.Log("APPLICATION_DOCUMENTS_ATTACHED", "Documents", documentId,
                "Документ автоматически подхвачен заявлениями: " + added);
    }

    /// <summary>Привязывает существующий документ к автомобилю и синхронизирует владельца в обе стороны.</summary>
    public static void AttachToVehicle(int vehicleId, int documentId)
    {
        var vehicle = Db.Query("SELECT CurrentOwnerID FROM dbo.Vehicles WHERE VehicleID=@id",
            Db.P("@id", vehicleId));
        if (vehicle.Rows.Count == 0) throw new InvalidOperationException("Автомобиль не найден.");
        var document = Db.Query("SELECT OwnerID, VehicleID FROM dbo.Documents WHERE DocumentID=@id",
            Db.P("@id", documentId));
        if (document.Rows.Count == 0) throw new InvalidOperationException("Документ не найден.");

        var vRow = vehicle.Rows[0];
        var dRow = document.Rows[0];
        int? vehicleOwner = Db.Int(vRow["CurrentOwnerID"]);
        int? documentOwner = Db.Int(dRow["OwnerID"]);

        Db.Execute("UPDATE dbo.Documents SET VehicleID=@vehicle WHERE DocumentID=@id",
            Db.P("@vehicle", vehicleId), Db.P("@id", documentId));

        // Владелец подхватывается автоматически: если он известен только у автомобиля —
        // записывается в документ, если только у документа — становится владельцем автомобиля.
        if (documentOwner == null && vehicleOwner != null)
            Db.Execute("UPDATE dbo.Documents SET OwnerID=@owner WHERE DocumentID=@id",
                Db.P("@owner", vehicleOwner.Value), Db.P("@id", documentId));
        else if (vehicleOwner == null && documentOwner != null)
            Db.Execute("UPDATE dbo.Vehicles SET CurrentOwnerID=@owner WHERE VehicleID=@id",
                Db.P("@owner", documentOwner.Value), Db.P("@id", vehicleId));

        AuditService.Log("DOCUMENT_ATTACHED", "Documents", documentId,
            "Документ привязан к автомобилю №" + vehicleId);
        AttachToActiveApplications(documentId, documentOwner ?? vehicleOwner ?? VehicleOwnerId(vehicleId), vehicleId);
    }

    public static int? VehicleOwnerId(int vehicleId)
    {
        var value = Db.Scalar("SELECT CurrentOwnerID FROM dbo.Vehicles WHERE VehicleID=@id",
            Db.P("@id", vehicleId));
        return value is null or DBNull ? null : Convert.ToInt32(value);
    }

    private static void AddFile(int documentId, string sourceFile, string storedPath) =>
        Db.Execute(@"INSERT INTO dbo.DocumentFiles (DocumentID, FileName, FilePath, FileSize)
                     VALUES (@id, @name, @path, @size)",
            Db.P("@id", documentId), Db.P("@name", Path.GetFileName(sourceFile)),
            Db.P("@path", storedPath), Db.P("@size", new FileInfo(storedPath).Length));

    private static void ReplaceFile(int documentId, string sourceFile, string storedPath)
    {
        var existing = Db.Query(
            "SELECT TOP 1 FileID, FilePath FROM dbo.DocumentFiles WHERE DocumentID=@id ORDER BY FileID",
            Db.P("@id", documentId));
        if (existing.Rows.Count == 0)
        {
            AddFile(documentId, sourceFile, storedPath);
            return;
        }

        var fileId = Convert.ToInt32(existing.Rows[0]["FileID"]);
        var oldPath = Convert.ToString(existing.Rows[0]["FilePath"]);
        Db.Execute(@"UPDATE dbo.DocumentFiles SET FileName=@name, FilePath=@path, FileSize=@size WHERE FileID=@id",
            Db.P("@name", Path.GetFileName(sourceFile)),
            Db.P("@path", storedPath),
            Db.P("@size", new FileInfo(storedPath).Length),
            Db.P("@id", fileId));
        if (!string.Equals(oldPath, storedPath, StringComparison.OrdinalIgnoreCase)) TryDeleteFile(oldPath);
    }

    public static int Create(int documentTypeId, int? ownerId, int? vehicleId, string number, string series,
        string issuedBy, DateTime? issuedDate, DateTime? expiryDate, string notes, string sourceFile)
    {
        if (ownerId == null && vehicleId == null)
            throw new InvalidOperationException("Документ должен быть привязан к владельцу или автомобилю.");

        // Документ автомобиля всегда связываем с его текущим владельцем,
        // чтобы владелец был виден в карточке и в реестре документов.
        if (ownerId == null && vehicleId is int vid) ownerId = VehicleOwnerId(vid);

        string storedPath = null;
        if (!string.IsNullOrWhiteSpace(sourceFile) && File.Exists(sourceFile))
            storedPath = CopyFile(sourceFile);

        var id = Db.Scalar<int>(@"
INSERT INTO dbo.Documents (DocumentTypeID, DocumentStatusID, OwnerID, VehicleID, DocumentNumber, Series,
       IssuedBy, IssuedDate, ExpiryDate, Notes, UploadedBy)
VALUES (@type, 1, @owner, @vehicle, @number, @series, @issuedBy, @issued, @expiry, @notes, @user);
SELECT CAST(SCOPE_IDENTITY() AS INT);",
            Db.P("@type", documentTypeId),
            Db.P("@owner", (object)ownerId ?? DBNull.Value),
            Db.P("@vehicle", (object)vehicleId ?? DBNull.Value),
            Db.P("@number", Db.ValueOrNull(number)),
            Db.P("@series", Db.ValueOrNull(series)),
            Db.P("@issuedBy", Db.ValueOrNull(issuedBy)),
            Db.P("@issued", (object)issuedDate ?? DBNull.Value),
            Db.P("@expiry", (object)expiryDate ?? DBNull.Value),
            Db.P("@notes", Db.ValueOrNull(notes)),
            Db.P("@user", Session.Current?.UserID));

        if (storedPath != null) AddFile(id, sourceFile, storedPath);

        AuditService.Log("DOCUMENT_ADDED", "Documents", id, "Добавлен документ: " + number);
        AttachToActiveApplications(id, ownerId, vehicleId);
        return id;
    }

    public static void AttachToApplication(int applicationId, int documentId)
    {
        Db.Execute(@"IF NOT EXISTS (SELECT 1 FROM dbo.ApplicationDocuments WHERE ApplicationID=@a AND DocumentID=@d)
                     INSERT INTO dbo.ApplicationDocuments (ApplicationID, DocumentID) VALUES (@a, @d)",
            Db.P("@a", applicationId), Db.P("@d", documentId));
    }

    /// <summary>Автоматически прикрепляет к заявлению документы автомобиля и документы владельца.
    /// Возвращает количество добавленных связей.</summary>
    public static int AttachOwnerAndVehicleDocuments(int applicationId)
    {
        var app = Db.Query("SELECT OwnerID, VehicleID FROM dbo.Applications WHERE ApplicationID=@id",
            Db.P("@id", applicationId));
        if (app.Rows.Count == 0) throw new InvalidOperationException("Заявление не найдено.");
        var ownerId = app.Rows[0]["OwnerID"] is DBNull ? 0 : Convert.ToInt32(app.Rows[0]["OwnerID"]);
        var vehicleId = app.Rows[0]["VehicleID"] is DBNull ? 0 : Convert.ToInt32(app.Rows[0]["VehicleID"]);
        if (ownerId == 0) return 0;

        var added = Db.Execute(@"
INSERT INTO dbo.ApplicationDocuments (ApplicationID, DocumentID)
SELECT @app, d.DocumentID
FROM dbo.Documents d
JOIN dbo.DocumentTypes dt ON dt.DocumentTypeID=d.DocumentTypeID
WHERE (d.VehicleID=@vehicle
       OR (d.OwnerID=@owner AND dt.AppliesToOwner=1))
  AND NOT EXISTS (SELECT 1 FROM dbo.ApplicationDocuments ad
                  WHERE ad.ApplicationID=@app AND ad.DocumentID=d.DocumentID)",
            Db.P("@app", applicationId), Db.P("@vehicle", vehicleId), Db.P("@owner", ownerId));

        if (added > 0)
            AuditService.Log("APPLICATION_DOCUMENTS_ATTACHED", "Applications", applicationId,
                "Автоматически прикреплено документов: " + added);
        return added;
    }

    public static void DetachFromApplication(int applicationId, int documentId)
    {
        Db.Execute("DELETE FROM dbo.ApplicationDocuments WHERE ApplicationID=@a AND DocumentID=@d",
            Db.P("@a", applicationId), Db.P("@d", documentId));
    }

    public static void SetStatus(int documentId, int statusId)
    {
        Db.Execute("UPDATE dbo.Documents SET DocumentStatusID=@s WHERE DocumentID=@id",
            Db.P("@s", statusId), Db.P("@id", documentId));
        var name = Db.Scalar("SELECT Name FROM dbo.DocumentStatuses WHERE DocumentStatusID=@id",
            Db.P("@id", statusId)) as string;
        AuditService.Log("DOCUMENT_STATUS_CHANGED", "Documents", documentId,
            "Изменён статус документа: " + (name ?? statusId.ToString()));
    }

    public static void Delete(int documentId)
    {
        var path = Db.Scalar("SELECT TOP 1 FilePath FROM dbo.DocumentFiles WHERE DocumentID=@id",
            Db.P("@id", documentId)) as string;
        Db.Execute("DELETE FROM dbo.ApplicationDocuments WHERE DocumentID=@id", Db.P("@id", documentId));
        Db.Execute("DELETE FROM dbo.DocumentFiles WHERE DocumentID=@id", Db.P("@id", documentId));
        Db.Execute("DELETE FROM dbo.Documents WHERE DocumentID=@id", Db.P("@id", documentId));
        TryDeleteFile(path);
        AuditService.Log("DOCUMENT_DELETED", "Documents", documentId, "Удалён документ");
    }

    public static void Open(string path)
    {
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            throw new InvalidOperationException("Файл документа не найден.");
        Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
    }

    public static string CopyFile(string source)
    {
        var dir = AppConfig.DocumentsFolder;
        var name = Guid.NewGuid().ToString("N")[..8] + "_" + Path.GetFileName(source);
        var dest = Path.Combine(dir, name);
        File.Copy(source, dest, overwrite: true);
        return dest;
    }

    private static void TryDeleteFile(string path)
    {
        try
        {
            if (!string.IsNullOrWhiteSpace(path) && File.Exists(path)) File.Delete(path);
        }
        catch { /* файл может быть занят */ }
    }
}
