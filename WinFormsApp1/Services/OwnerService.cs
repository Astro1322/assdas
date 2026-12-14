using System.Data;
using GAI.Data;
using GAI.Models;

namespace GAI.Services;

public static class OwnerService
{
    private const string BaseSelect = @"
SELECT o.OwnerID, o.OwnerTypeID, o.OwnershipTypeID, ot.Name AS OwnerTypeName, ow.Name AS OwnershipTypeName,
       o.FullName, o.BirthDate, o.INN, o.PassportSeries, o.PassportNumber, o.PassportIssuedBy, o.PassportIssuedDate,
       o.Address, o.Phone, o.Email, o.RepresentativeOf, o.PowerOfAttorneyNumber, o.PowerOfAttorneyDate,
       o.PowerOfAttorneyExpiry, o.IsActive, o.CreatedAt,
       (SELECT COUNT(*) FROM dbo.Vehicles v WHERE v.CurrentOwnerID=o.OwnerID) AS VehiclesCount
FROM dbo.Owners o
JOIN dbo.OwnerTypes ot ON ot.OwnerTypeID=o.OwnerTypeID
JOIN dbo.OwnershipTypes ow ON ow.OwnershipTypeID=o.OwnershipTypeID";

    public static DataTable Search(string text = "")
    {
        return Db.Query(BaseSelect + @"
WHERE (@text = N'' OR o.FullName LIKE @like OR o.Phone LIKE @like
       OR o.PassportNumber LIKE @like OR o.PassportSeries LIKE @like OR o.INN LIKE @like)
ORDER BY o.FullName",
            Db.P("@text", text ?? ""), Db.P("@like", "%" + (text ?? "").Trim() + "%"));
    }

    public static Owner Get(int id)
    {
        var t = Db.Query(BaseSelect + " WHERE o.OwnerID=@id", Db.P("@id", id));
        if (t.Rows.Count == 0) return null;
        var r = t.Rows[0];
        return new Owner
        {
            OwnerID = Convert.ToInt32(r["OwnerID"]),
            OwnerTypeID = Convert.ToInt32(r["OwnerTypeID"]),
            OwnershipTypeID = Convert.ToInt32(r["OwnershipTypeID"]),
            OwnerTypeName = Convert.ToString(r["OwnerTypeName"]),
            OwnershipTypeName = Convert.ToString(r["OwnershipTypeName"]),
            FullName = Convert.ToString(r["FullName"]),
            BirthDate = Db.Date(r["BirthDate"]),
            INN = Convert.ToString(r["INN"]),
            PassportSeries = Convert.ToString(r["PassportSeries"]),
            PassportNumber = Convert.ToString(r["PassportNumber"]),
            PassportIssuedBy = Convert.ToString(r["PassportIssuedBy"]),
            PassportIssuedDate = Db.Date(r["PassportIssuedDate"]),
            Address = Convert.ToString(r["Address"]),
            Phone = Convert.ToString(r["Phone"]),
            Email = Convert.ToString(r["Email"]),
            RepresentativeOf = Convert.ToString(r["RepresentativeOf"]),
            PowerOfAttorneyNumber = Convert.ToString(r["PowerOfAttorneyNumber"]),
            PowerOfAttorneyDate = Db.Date(r["PowerOfAttorneyDate"]),
            PowerOfAttorneyExpiry = Db.Date(r["PowerOfAttorneyExpiry"]),
            IsActive = Convert.ToBoolean(r["IsActive"])
        };
    }

    public static int Save(Owner o)
    {
        if (string.IsNullOrWhiteSpace(o.FullName))
            throw new InvalidOperationException("Укажите ФИО или наименование владельца.");
        if (o.OwnerTypeID == 1 && string.IsNullOrWhiteSpace(o.PassportNumber))
            throw new InvalidOperationException("Для физического лица укажите номер паспорта.");

        if (o.OwnerID == 0)
        {
            var id = Db.Scalar<int>(@"
INSERT INTO dbo.Owners (OwnerTypeID, OwnershipTypeID, FullName, BirthDate, INN, PassportSeries, PassportNumber,
       PassportIssuedBy, PassportIssuedDate, Address, Phone, Email, RepresentativeOf,
       PowerOfAttorneyNumber, PowerOfAttorneyDate, PowerOfAttorneyExpiry, CreatedBy, IsActive)
VALUES (@type, @ownership, @name, @birth, @inn, @pseries, @pnumber, @pissued, @pdate,
       @address, @phone, @email, @rep, @poaNumber, @poaDate, @poaExpiry, @creator, @active);
SELECT CAST(SCOPE_IDENTITY() AS INT);",
                P(o).Append(Db.P("@creator", Session.Current?.UserID)).ToArray());
            AuditService.Log("OWNER_CREATED", "Owners", id, "Создан владелец: " + o.FullName);
            return id;
        }

        Db.Execute(@"
UPDATE dbo.Owners SET OwnerTypeID=@type, OwnershipTypeID=@ownership, FullName=@name, BirthDate=@birth,
       INN=@inn, PassportSeries=@pseries, PassportNumber=@pnumber, PassportIssuedBy=@pissued,
       PassportIssuedDate=@pdate, Address=@address, Phone=@phone, Email=@email, RepresentativeOf=@rep,
       PowerOfAttorneyNumber=@poaNumber, PowerOfAttorneyDate=@poaDate, PowerOfAttorneyExpiry=@poaExpiry,
       IsActive=@active
WHERE OwnerID=@id", P(o, includeId: true));
        AuditService.Log("OWNER_UPDATED", "Owners", o.OwnerID, "Изменён владелец: " + o.FullName);
        return o.OwnerID;
    }

    public static void Delete(int id)
    {
        var used = Db.Scalar<int>("SELECT COUNT(*) FROM dbo.Applications WHERE OwnerID=@id", Db.P("@id", id));
        if (used > 0) throw new InvalidOperationException("Владелец используется в заявлениях. Удаление невозможно.");

        var vehicles = Db.Scalar<int>("SELECT COUNT(*) FROM dbo.Vehicles WHERE CurrentOwnerID=@id", Db.P("@id", id));
        if (vehicles > 0)
            throw new InvalidOperationException("За владельцем закреплены автомобили. Сначала измените их владельца.");

        var plates = Db.Scalar<int>("SELECT COUNT(*) FROM dbo.LicensePlates WHERE OwnerID=@id", Db.P("@id", id));
        if (plates > 0)
            throw new InvalidOperationException("За владельцем закреплены государственные номера. Сначала удалите или переоформите их.");

        Db.ExecuteInTransaction((cn, tx) =>
        {
            using var detach = new Microsoft.Data.SqlClient.SqlCommand(@"
DELETE FROM dbo.VehicleOwnershipHistory WHERE OwnerID=@id;
DELETE ad FROM dbo.ApplicationDocuments ad
JOIN dbo.Documents d ON d.DocumentID=ad.DocumentID
WHERE d.OwnerID=@id;
DELETE df FROM dbo.DocumentFiles df
JOIN dbo.Documents d ON d.DocumentID=df.DocumentID
WHERE d.OwnerID=@id;
DELETE FROM dbo.Documents WHERE OwnerID=@id;
DELETE FROM dbo.Owners WHERE OwnerID=@id;", cn, tx);
            detach.Parameters.AddWithValue("@id", id);
            detach.ExecuteNonQuery();
        });
        AuditService.Log("OWNER_DELETED", "Owners", id, "Удалён владелец");
    }

    public static DataTable Vehicles(int ownerId) => Db.Query(@"
SELECT v.VehicleID, v.VIN, v.RegistrationNumber, b.Name AS BrandName, m.Name AS ModelName,
       v.ManufactureYear, v.IsDisposed
FROM dbo.Vehicles v
JOIN dbo.VehicleBrands b ON b.BrandID=v.BrandID
JOIN dbo.VehicleModels m ON m.ModelID=v.ModelID
WHERE v.CurrentOwnerID=@id ORDER BY b.Name, m.Name", Db.P("@id", ownerId));

    private static Microsoft.Data.SqlClient.SqlParameter[] P(Owner o, bool includeId = false)
    {
        var list = new List<Microsoft.Data.SqlClient.SqlParameter>
        {
            Db.P("@type", o.OwnerTypeID),
            Db.P("@ownership", o.OwnershipTypeID),
            Db.P("@name", o.FullName.Trim()),
            Db.P("@birth", (object)o.BirthDate ?? DBNull.Value),
            Db.P("@inn", Db.ValueOrNull(o.INN)),
            Db.P("@pseries", Db.ValueOrNull(o.PassportSeries)),
            Db.P("@pnumber", Db.ValueOrNull(o.PassportNumber)),
            Db.P("@pissued", Db.ValueOrNull(o.PassportIssuedBy)),
            Db.P("@pdate", (object)o.PassportIssuedDate ?? DBNull.Value),
            Db.P("@address", Db.ValueOrNull(o.Address)),
            Db.P("@phone", Db.ValueOrNull(o.Phone)),
            Db.P("@email", Db.ValueOrNull(o.Email)),
            Db.P("@rep", Db.ValueOrNull(o.RepresentativeOf)),
            Db.P("@poaNumber", Db.ValueOrNull(o.PowerOfAttorneyNumber)),
            Db.P("@poaDate", (object)o.PowerOfAttorneyDate ?? DBNull.Value),
            Db.P("@poaExpiry", (object)o.PowerOfAttorneyExpiry ?? DBNull.Value),
            Db.P("@active", o.IsActive)
        };
        if (includeId) list.Add(Db.P("@id", o.OwnerID));
        return list.ToArray();
    }
}
