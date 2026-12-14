using GAI.Models;
using System.Data;
using Microsoft.Data.SqlClient;
using GAI.Data;

namespace GAI.Services;

public static class ApplicationService
{
    public const string StatusInWork = "IN_WORK";
    public const string StatusInspection = "INSPECTION";
    public const string StatusApproved = "APPROVED";
    public const string StatusRejected = "REJECTED";
    public const string StatusWithdrawn = "WITHDRAWN";

    public static int StatusId(string code) =>
        Db.Scalar<int>("SELECT StatusID FROM dbo.ApplicationStatuses WHERE Code=@c", Db.P("@c", code));

    public static DataTable Search(string text = "", int statusId = 0, int employeeId = 0,
        DateTime? from = null, DateTime? to = null)
    {
        return Db.Query(@"
SELECT a.ApplicationID, a.ApplicationNumber, a.ApplicationDate, s.Name AS StatusName, s.Code AS StatusCode,
       o.FullName AS OwnerName, v.RegistrationNumber, v.VIN,
       b.Name + N' ' + m.Name AS VehicleName,
       act.Name AS ActionName, u.FullName AS OperatorName, i.FullName AS InspectorName
FROM dbo.Applications a
JOIN dbo.ApplicationStatuses s ON s.StatusID=a.StatusID
JOIN dbo.Owners o ON o.OwnerID=a.OwnerID
JOIN dbo.Vehicles v ON v.VehicleID=a.VehicleID
JOIN dbo.VehicleBrands b ON b.BrandID=v.BrandID
JOIN dbo.VehicleModels m ON m.ModelID=v.ModelID
JOIN dbo.RegistrationActionTypes act ON act.ActionTypeID=a.ActionTypeID
JOIN dbo.Users u ON u.UserID=a.OperatorID
LEFT JOIN dbo.Users i ON i.UserID=a.InspectorID
WHERE (@text=N'' OR a.ApplicationNumber LIKE @like OR o.FullName LIKE @like OR v.VIN LIKE @like
       OR v.RegistrationNumber LIKE @like)
  AND (@status=0 OR a.StatusID=@status)
  AND (@employee=0 OR a.OperatorID=@employee OR a.InspectorID=@employee)
  AND (@from IS NULL OR a.ApplicationDate >= @from)
  AND (@to IS NULL OR a.ApplicationDate <= @to)
ORDER BY a.ApplicationDate DESC, a.ApplicationID DESC",
            Db.P("@text", text ?? ""), Db.P("@like", "%" + (text ?? "").Trim() + "%"),
            Db.P("@status", statusId), Db.P("@employee", employeeId),
            Db.P("@from", (object)from?.Date ?? DBNull.Value),
            Db.P("@to", (object)to?.Date ?? DBNull.Value));
    }

    public static DataTable Get(int id)
    {
        return Db.Query(@"
SELECT a.*, s.Name AS StatusName, s.Code AS StatusCode, s.IsLocked,
       o.FullName AS OwnerName, o.Phone AS OwnerPhone, o.Address AS OwnerAddress,
       o.PassportSeries, o.PassportNumber, o.OwnerTypeID, o.OwnershipTypeID,
       v.VIN, v.BodyNumber, v.ChassisNumber, v.RegistrationNumber, v.ManufactureYear,
       b.Name AS BrandName, m.Name AS ModelName, c.Name AS ColorName, cat.Code AS CategoryCode,
       act.Name AS ActionName, u.FullName AS OperatorName, i.FullName AS InspectorName
FROM dbo.Applications a
JOIN dbo.ApplicationStatuses s ON s.StatusID=a.StatusID
JOIN dbo.Owners o ON o.OwnerID=a.OwnerID
JOIN dbo.Vehicles v ON v.VehicleID=a.VehicleID
JOIN dbo.VehicleBrands b ON b.BrandID=v.BrandID
JOIN dbo.VehicleModels m ON m.ModelID=v.ModelID
LEFT JOIN dbo.VehicleColors c ON c.ColorID=v.ColorID
LEFT JOIN dbo.VehicleCategories cat ON cat.CategoryID=v.CategoryID
JOIN dbo.RegistrationActionTypes act ON act.ActionTypeID=a.ActionTypeID
JOIN dbo.Users u ON u.UserID=a.OperatorID
LEFT JOIN dbo.Users i ON i.UserID=a.InspectorID
WHERE a.ApplicationID=@id", Db.P("@id", id));
    }

    public static int Create(int ownerId, int vehicleId, int actionTypeId, string comment, int? inspectorId = null)
    {
        if (ownerId <= 0) throw new InvalidOperationException("Выберите владельца.");
        if (vehicleId <= 0) throw new InvalidOperationException("Выберите автомобиль.");
        if (actionTypeId <= 0) throw new InvalidOperationException("Выберите вид регистрационного действия.");

        var exists = Db.Scalar<int>(@"
SELECT COUNT(*) FROM dbo.Applications
WHERE VehicleID=@v AND StatusID NOT IN (SELECT StatusID FROM dbo.ApplicationStatuses WHERE Code IN ('APPROVED','REJECTED','WITHDRAWN'))",
            Db.P("@v", vehicleId));
        if (exists > 0)
            throw new InvalidOperationException("По этому автомобилю уже есть незавершённое заявление.");

        var number = NextNumber();
        var statusId = StatusId(StatusInWork);
        int id = 0;
        int attached = 0;
        Db.ExecuteInTransaction((cn, tx) =>
        {
            using var cmd = new SqlCommand(@"
INSERT INTO dbo.Applications (ApplicationNumber, OwnerID, VehicleID, OperatorID, InspectorID, StatusID,
       ActionTypeID, ApplicationDate, Comment, CreatedAt, UpdatedAt)
VALUES (@number, @owner, @vehicle, @operator, @inspector, @status, @action, CAST(SYSDATETIME() AS DATE), @comment,
        SYSDATETIME(), SYSDATETIME());
SELECT CAST(SCOPE_IDENTITY() AS INT);", cn, tx);
            cmd.Parameters.AddWithValue("@number", number);
            cmd.Parameters.AddWithValue("@owner", ownerId);
            cmd.Parameters.AddWithValue("@vehicle", vehicleId);
            cmd.Parameters.AddWithValue("@operator", Session.Current?.UserID ?? 0);
            cmd.Parameters.AddWithValue("@inspector", (object)inspectorId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@status", statusId);
            cmd.Parameters.AddWithValue("@action", actionTypeId);
            cmd.Parameters.AddWithValue("@comment", Db.ValueOrNull(comment));
            id = (int)cmd.ExecuteScalar();

            AddHistory(cn, tx, id, null, statusId, "Заявление создано");

            // Автоматически подхватываем документы автомобиля и владельца.
            using var docs = new SqlCommand(@"
INSERT INTO dbo.ApplicationDocuments (ApplicationID, DocumentID)
SELECT @app, d.DocumentID
FROM dbo.Documents d
JOIN dbo.DocumentTypes dt ON dt.DocumentTypeID=d.DocumentTypeID
WHERE (d.VehicleID=@vehicle
       OR (d.OwnerID=@owner AND dt.AppliesToOwner=1))
  AND NOT EXISTS (SELECT 1 FROM dbo.ApplicationDocuments ad
                  WHERE ad.ApplicationID=@app AND ad.DocumentID=d.DocumentID)", cn, tx);
            docs.Parameters.AddWithValue("@app", id);
            docs.Parameters.AddWithValue("@owner", ownerId);
            docs.Parameters.AddWithValue("@vehicle", vehicleId);
            attached = docs.ExecuteNonQuery();
        });

        AuditService.Log("APPLICATION_CREATED", "Applications", id,
            "Создано заявление " + number + (attached > 0 ? $". Автоматически подхвачено документов: {attached}" : ""));
        return id;
    }

    public static string NextNumber()
    {
        var prefix = "APP-" + DateTime.Now.ToString("yyyyMMdd") + "-";
        var last = Db.Scalar(
            "SELECT MAX(ApplicationNumber) FROM dbo.Applications WHERE ApplicationNumber LIKE @p",
            Db.P("@p", prefix + "%")) as string;
        var n = 1;
        if (last != null && int.TryParse(last[^4..], out var parsed)) n = parsed + 1;
        return prefix + n.ToString("0000");
    }


    public static List<string> ValidateForTransfer(int applicationId) =>
        ValidateStage(applicationId, "OPERATOR", "Проверка", " (нет результата)", final: false);

    public static List<string> ValidateForDecision(int applicationId) =>
        ValidateStage(applicationId, "INSPECTOR", "Финальная проверка", "", final: true);

    private static List<string> ValidateStage(int applicationId, string stage, string label,
        string noResult, bool final)
    {
        var problems = new List<string>();
        problems.AddRange(MissingMandatoryDocuments(applicationId));

        var fails = Db.Query(@"
SELECT ct.Name, cr.ResultCode FROM dbo.CheckTypes ct
LEFT JOIN dbo.CheckResults cr ON cr.CheckTypeID=ct.CheckTypeID AND cr.ApplicationID=@a
WHERE ct.StageID=(SELECT StageID FROM dbo.CheckStages WHERE Code=@stage)
  AND ct.IsMandatory=1 AND (cr.CheckResultID IS NULL OR cr.ResultCode NOT IN ('OK','NA'))",
            Db.P("@a", applicationId), Db.P("@stage", stage));
        foreach (DataRow r in fails.Rows)
            problems.Add(label + " «" + r[0] + "» не пройдена" +
                         (r["ResultCode"] is DBNull ? noResult : " — " + ResultName(Convert.ToString(r["ResultCode"]))));

        if (!final) return problems;

        var inspection = Db.Scalar<int>("SELECT COUNT(*) FROM dbo.VehicleInspections WHERE ApplicationID=@a", Db.P("@a", applicationId));
        if (inspection == 0)
        {
            problems.Add("Не зафиксирован осмотр автомобиля.");
        }
        else
        {
            // Осмотр должен быть заполнен полностью: каждая позиция — «Да» или «Нет».
            var insp = Db.Query(@"
SELECT VinMatches, MarkingsReadable, MarkingsAltered, ConstructionChanged,
       ConstructionLegalized, ConstructionDocument, MatchesDocuments
FROM dbo.VehicleInspections WHERE ApplicationID=@a", Db.P("@a", applicationId)).Rows[0];

            void Required(string column, string label)
            {
                if (insp[column] is DBNull) problems.Add("Осмотр: не отмечен пункт «" + label + "».");
                else if (!Convert.ToBoolean(insp[column])) problems.Add("Осмотр: не выполнено — «" + label + "».");
            }

            Required("VinMatches", "VIN соответствует документам");
            Required("MarkingsReadable", "маркировка нанесена и читается");
            Required("MatchesDocuments", "автомобиль соответствует документам");

            if (insp["MarkingsAltered"] is DBNull) problems.Add("Осмотр: не отмечено наличие признаков изменения маркировки.");
            else if (Convert.ToBoolean(insp["MarkingsAltered"])) problems.Add("Осмотр: обнаружены признаки изменения маркировки.");

            if (insp["ConstructionChanged"] is DBNull)
            {
                problems.Add("Осмотр: не отмечено изменение конструкции.");
            }
            else if (Convert.ToBoolean(insp["ConstructionChanged"]))
            {
                // Изменённая конструкция допустима, только если изменения узаконены документами.
                if (insp["ConstructionLegalized"] is DBNull)
                    problems.Add("Осмотр: не отмечено, узаконены ли изменения конструкции.");
                else if (!Convert.ToBoolean(insp["ConstructionLegalized"]))
                    problems.Add("Осмотр: изменения конструкции не узаконены.");
                else if (string.IsNullOrWhiteSpace(Convert.ToString(insp["ConstructionDocument"])))
                    problems.Add("Осмотр: не указаны реквизиты разрешения/свидетельства на изменение конструкции.");
            }
        }

        var restrictions = Db.Scalar<int>(@"
SELECT COUNT(*) FROM dbo.RestrictionResults rr
JOIN dbo.RestrictionTypes rt ON rt.RestrictionTypeID=rr.RestrictionTypeID
WHERE rr.ApplicationID=@a AND rr.IsFound=1", Db.P("@a", applicationId));
        if (restrictions > 0) problems.Add("Обнаружены ограничения/арест/розыск — регистрация невозможна.");

        var unpaid = Db.Scalar<int>(@"
SELECT COUNT(*) FROM dbo.Payments p
JOIN dbo.PaymentStatuses s ON s.PaymentStatusID=p.PaymentStatusID
WHERE p.ApplicationID=@a AND s.Code<>'PAID'", Db.P("@a", applicationId));
        if (unpaid > 0) problems.Add("Имеются неоплаченные государственные пошлины.");

        return problems;
    }

    public static List<string> MissingMandatoryDocuments(int applicationId)
    {
        var list = new List<string>();
        var t = Db.Query(@"
SELECT dt.Name FROM dbo.DocumentTypes dt
WHERE dt.IsMandatory=1
  AND NOT EXISTS (SELECT 1 FROM dbo.ApplicationDocuments ad
                  JOIN dbo.Documents d ON d.DocumentID=ad.DocumentID
                  WHERE ad.ApplicationID=@a AND d.DocumentTypeID=dt.DocumentTypeID)
ORDER BY dt.SortOrder", Db.P("@a", applicationId));
        foreach (DataRow r in t.Rows) list.Add("Отсутствует обязательный документ: " + r[0]);
        return list;
    }

    public static void TransferToInspector(int applicationId, int inspectorId)
    {
        var code = StatusCode(applicationId);
        if (code != StatusInWork)
            throw new InvalidOperationException("Передать инспектору можно только заявление, находящееся в работе у оператора.");

        var problems = ValidateForTransfer(applicationId);
        if (problems.Count > 0)
            throw new InvalidOperationException("Заявление нельзя передать инспектору:\n• " + string.Join("\n• ", problems));

        var status = StatusId(StatusInspection);
        Db.ExecuteInTransaction((cn, tx) =>
        {
            using var cmd = new SqlCommand(@"
UPDATE dbo.Applications SET StatusID=@status, InspectorID=@inspector, SubmittedAt=SYSDATETIME(),
       UpdatedAt=SYSDATETIME() WHERE ApplicationID=@id", cn, tx);
            cmd.Parameters.AddWithValue("@status", status);
            cmd.Parameters.AddWithValue("@inspector", inspectorId);
            cmd.Parameters.AddWithValue("@id", applicationId);
            cmd.ExecuteNonQuery();

            using var assign = new SqlCommand(@"
INSERT INTO dbo.ApplicationAssignments (ApplicationID, InspectorID, AssignedBy) VALUES (@id, @inspector, @by)", cn, tx);
            assign.Parameters.AddWithValue("@id", applicationId);
            assign.Parameters.AddWithValue("@inspector", inspectorId);
            assign.Parameters.AddWithValue("@by", Session.Current?.UserID ?? inspectorId);
            assign.ExecuteNonQuery();

            AddHistory(cn, tx, applicationId, null, status, "Заявление передано инспектору");
        });
        AuditService.Log("APPLICATION_TRANSFERRED", "Applications", applicationId, "Передано инспектору");
    }

    public static void Decide(int applicationId, string decision, string comment, int? rejectionReasonId)
    {
        var code = StatusCode(applicationId);
        if (code != StatusInspection)
            throw new InvalidOperationException("Решение можно принять только по заявлению на финальной проверке.");

        if (decision == "APPROVE")
        {
            var problems = ValidateForDecision(applicationId);
            if (problems.Count > 0)
                throw new InvalidOperationException("Регистрацию нельзя одобрить:\n• " + string.Join("\n• ", problems));
        }
        else if (decision == "REJECT" && rejectionReasonId == null)
        {
            throw new InvalidOperationException("Для отказа укажите причину.");
        }

        var (statusCode, historyComment, auditAction) = decision switch
        {
            "APPROVE" => (StatusApproved, "Регистрация одобрена", "APPLICATION_APPROVED"),
            "REJECT" => (StatusRejected, "В регистрации отказано", "APPLICATION_REJECTED"),
            "RETURN" => (StatusInWork, "Заявление возвращено оператору", "APPLICATION_RETURNED"),
            _ => throw new InvalidOperationException("Неизвестное решение.")
        };
        var statusId = StatusId(statusCode);
        var app = Db.Query("SELECT StatusID, VehicleID, OwnerID, ApplicationNumber FROM dbo.Applications WHERE ApplicationID=@id",
            Db.P("@id", applicationId)).Rows[0];
        var oldStatus = Convert.ToInt32(app["StatusID"]);
        var vehicleId = Convert.ToInt32(app["VehicleID"]);
        var ownerId = Convert.ToInt32(app["OwnerID"]);
        var appNumber = Convert.ToString(app["ApplicationNumber"]);

        var decisionId = 0;
        Db.ExecuteInTransaction((cn, tx) =>
        {
            using var cmd = new SqlCommand(@"
INSERT INTO dbo.ApplicationDecisions (ApplicationID, InspectorID, DecisionType, DecisionDate, DecisionComment)
VALUES (@app, @inspector, @type, SYSDATETIME(), @comment);
SELECT CAST(SCOPE_IDENTITY() AS INT);
UPDATE dbo.Applications SET StatusID=@status, DecidedAt=SYSDATETIME(), UpdatedAt=SYSDATETIME()
WHERE ApplicationID=@app;", cn, tx);
            cmd.Parameters.AddWithValue("@app", applicationId);
            cmd.Parameters.AddWithValue("@inspector", Session.Current?.UserID ?? 0);
            cmd.Parameters.AddWithValue("@type", decision);
            cmd.Parameters.AddWithValue("@status", statusId);
            cmd.Parameters.AddWithValue("@comment", Db.ValueOrNull(comment));
            decisionId = Convert.ToInt32(cmd.ExecuteScalar());

            if (decision == "REJECT" && rejectionReasonId is int reasonId)
            {
                using var reason = new SqlCommand(@"
INSERT INTO dbo.DecisionReasons (DecisionID, ReasonID, Comment)
VALUES (@decision, @reason, @comment)", cn, tx);
                reason.Parameters.AddWithValue("@decision", decisionId);
                reason.Parameters.AddWithValue("@reason", reasonId);
                reason.Parameters.AddWithValue("@comment", Db.ValueOrNull(comment));
                reason.ExecuteNonQuery();
            }

            if (decision == "APPROVE")
            {
                using var owner = new SqlCommand("UPDATE dbo.Vehicles SET CurrentOwnerID=@owner WHERE VehicleID=@vehicle", cn, tx);
                owner.Parameters.AddWithValue("@owner", ownerId);
                owner.Parameters.AddWithValue("@vehicle", vehicleId);
                owner.ExecuteNonQuery();

                // Одобрение заявления фиксирует новый период владения автомобилем.
                OwnershipService.SyncOwner(cn, tx, vehicleId, ownerId, DateTime.Today,
                    "Заявление " + appNumber);
            }

            AddHistory(cn, tx, applicationId, oldStatus, statusId, historyComment);
        });

        AuditService.Log(auditAction, "Applications", applicationId, comment);
    }

    public static void Withdraw(int applicationId)
    {
        var code = StatusCode(applicationId);
        if (code is StatusApproved or StatusRejected or StatusWithdrawn)
            throw new InvalidOperationException("Заявление уже закрыто и не может быть отозвано.");
        SetStatus(applicationId, StatusWithdrawn, "Заявление отозвано", "APPLICATION_WITHDRAWN");
    }

    /// <summary>Меняет статус заявления, пишет историю и журнал действий.</summary>
    private static void SetStatus(int applicationId, string statusCode, string historyComment, string auditAction)
    {
        var statusId = StatusId(statusCode);
        var old = Db.Scalar<int>("SELECT StatusID FROM dbo.Applications WHERE ApplicationID=@id", Db.P("@id", applicationId));
        Db.Execute("UPDATE dbo.Applications SET StatusID=@s, UpdatedAt=SYSDATETIME() WHERE ApplicationID=@id",
            Db.P("@s", statusId), Db.P("@id", applicationId));
        AddHistory(null, null, applicationId, old, statusId, historyComment);
        AuditService.Log(auditAction, "Applications", applicationId, historyComment);
    }

    public static DataTable History(int applicationId) => Db.Query(@"
SELECT h.ChangedAt, s.Name AS NewStatus, os.Name AS OldStatus, u.FullName AS ChangedByName, h.Comment
FROM dbo.ApplicationHistory h
JOIN dbo.ApplicationStatuses s ON s.StatusID=h.NewStatusID
LEFT JOIN dbo.ApplicationStatuses os ON os.StatusID=h.OldStatusID
JOIN dbo.Users u ON u.UserID=h.ChangedBy
WHERE h.ApplicationID=@id ORDER BY h.ChangedAt DESC, h.HistoryID DESC", Db.P("@id", applicationId));

    public static DataTable Decisions(int applicationId) => Db.Query(@"
SELECT d.DecisionDate,
       CASE d.DecisionType WHEN 'APPROVE' THEN N'Одобрено'
                           WHEN 'REJECT' THEN N'Отказано'
                           ELSE d.DecisionType END AS DecisionType,
       d.DecisionComment, u.FullName AS InspectorName,
       (SELECT TOP 1 rr.Name FROM dbo.DecisionReasons dr JOIN dbo.RejectionReasons rr ON rr.ReasonID=dr.ReasonID
        WHERE dr.DecisionID=d.DecisionID) AS ReasonName
FROM dbo.ApplicationDecisions d JOIN dbo.Users u ON u.UserID=d.InspectorID
WHERE d.ApplicationID=@id", Db.P("@id", applicationId));

    private static void AddHistory(SqlConnection cn, SqlTransaction tx, int applicationId, int? oldStatus, int newStatus, string comment)
    {
        if (cn != null)
        {
            using var cmd = new SqlCommand(@"
INSERT INTO dbo.ApplicationHistory (ApplicationID, OldStatusID, NewStatusID, ChangedBy, Comment)
VALUES (@app, @old, @new, @user, @comment)", cn, tx);
            cmd.Parameters.AddWithValue("@app", applicationId);
            cmd.Parameters.AddWithValue("@old", (object)oldStatus ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@new", newStatus);
            cmd.Parameters.AddWithValue("@user", Session.Current?.UserID ?? 0);
            cmd.Parameters.AddWithValue("@comment", Db.ValueOrNull(comment));
            cmd.ExecuteNonQuery();
            return;
        }

        int? oldValue = oldStatus;
        Db.Execute(@"INSERT INTO dbo.ApplicationHistory (ApplicationID, OldStatusID, NewStatusID, ChangedBy, Comment)
                     VALUES (@app, @old, @new, @user, @comment)",
            Db.P("@app", applicationId), Db.P("@old", (object)oldValue ?? DBNull.Value), Db.P("@new", newStatus),
            Db.P("@user", Session.Current?.UserID ?? 0), Db.P("@comment", Db.ValueOrNull(comment)));
    }

    private static string ResultName(string code) => Db.Scalar(
        "SELECT Name FROM dbo.CheckResultValues WHERE ResultCode=@c", Db.P("@c", code)) as string ?? code;

    public static string StatusCode(int applicationId) => Convert.ToString(Db.Scalar(@"
SELECT s.Code FROM dbo.Applications a
JOIN dbo.ApplicationStatuses s ON s.StatusID=a.StatusID
WHERE a.ApplicationID=@id", Db.P("@id", applicationId))) ?? "";
}
