using GAI.Models;
using System.Data;
using Microsoft.Data.SqlClient;
using GAI.Data;

namespace GAI.Services;

public class CheckEntry
{
    public int CheckTypeId { get; set; }
    public string ResultCode { get; set; } = "NOT_CHECKED";
    public string Comment { get; set; } = "";
}

/// <summary>Предварительные и финальные проверки заявления.</summary>
public static class CheckService
{
    public static DataTable Load(int applicationId, string stageCode)
    {
        return Db.Query(@"
SELECT ct.CheckTypeID, ct.Name AS CheckName, ct.Category, ct.IsMandatory,
       ISNULL(cr.ResultCode, 'NOT_CHECKED') AS ResultCode,
       ISNULL(rv.Name, N'Не проверено') AS ResultName,
       ISNULL(cr.Comment, N'') AS Comment,
       cr.CheckDate, u.FullName AS CheckedByName
FROM dbo.CheckTypes ct
JOIN dbo.CheckStages cs ON cs.StageID=ct.StageID
LEFT JOIN dbo.CheckResults cr ON cr.CheckTypeID=ct.CheckTypeID AND cr.ApplicationID=@app
LEFT JOIN dbo.CheckResultValues rv ON rv.ResultCode=cr.ResultCode
LEFT JOIN dbo.Users u ON u.UserID=cr.EmployeeID
WHERE cs.Code=@stage
ORDER BY ct.Category, ct.SortOrder",
            Db.P("@app", applicationId), Db.P("@stage", stageCode));
    }

    public static void Save(int applicationId, string stageCode, IEnumerable<CheckEntry> entries)
    {
        var stageId = Db.Scalar<int>("SELECT StageID FROM dbo.CheckStages WHERE Code=@c", Db.P("@c", stageCode));
        var employeeId = Session.Current?.UserID ?? 0;
        var count = 0;

        Db.ExecuteInTransaction((cn, tx) =>
        {
            foreach (var entry in entries)
            {
                if (!string.IsNullOrWhiteSpace(entry.Comment) && entry.Comment.Length > 500)
                    entry.Comment = entry.Comment[..500];

                using var cmd = new SqlCommand(@"
IF EXISTS (SELECT 1 FROM dbo.CheckResults WHERE ApplicationID=@app AND CheckTypeID=@type)
    UPDATE dbo.CheckResults SET StageID=@stage, EmployeeID=@emp, ResultCode=@result,
           Comment=@comment, CheckDate=SYSDATETIME()
    WHERE ApplicationID=@app AND CheckTypeID=@type
ELSE
    INSERT INTO dbo.CheckResults (ApplicationID, CheckTypeID, StageID, EmployeeID, ResultCode, Comment)
    VALUES (@app, @type, @stage, @emp, @result, @comment)", cn, tx);
                cmd.Parameters.AddWithValue("@app", applicationId);
                cmd.Parameters.AddWithValue("@type", entry.CheckTypeId);
                cmd.Parameters.AddWithValue("@stage", stageId);
                cmd.Parameters.AddWithValue("@emp", employeeId);
                cmd.Parameters.AddWithValue("@result", entry.ResultCode);
                cmd.Parameters.AddWithValue("@comment", Db.ValueOrNull(entry.Comment));
                cmd.ExecuteNonQuery();
                count++;
            }
        });

        AuditService.Log("CHECKS_SAVED", "Applications", applicationId,
            $"Сохранены результаты проверки ({stageCode}), записей: {count}");
    }

    public static (int Total, int Passed) Progress(int applicationId, string stageCode)
    {
        var t = Db.Query(@"
SELECT COUNT(*) AS Total,
       SUM(CASE WHEN cr.ResultCode IN ('OK','NA') THEN 1 ELSE 0 END) AS Passed
FROM dbo.CheckTypes ct
JOIN dbo.CheckStages cs ON cs.StageID=ct.StageID
LEFT JOIN dbo.CheckResults cr ON cr.CheckTypeID=ct.CheckTypeID AND cr.ApplicationID=@app
WHERE cs.Code=@stage AND ct.IsMandatory=1", Db.P("@app", applicationId), Db.P("@stage", stageCode));
        if (t.Rows.Count == 0) return (0, 0);
        var total = Convert.ToInt32(t.Rows[0]["Total"]);
        var passed = t.Rows[0]["Passed"] is DBNull ? 0 : Convert.ToInt32(t.Rows[0]["Passed"]);
        return (total, passed);
    }

    public static DataTable RestrictionResults(int applicationId) => Db.Query(@"
SELECT rt.RestrictionTypeID, rt.Name, ISNULL(rr.IsFound, 0) AS IsFound, ISNULL(rr.Comment, N'') AS Comment
FROM dbo.RestrictionTypes rt
LEFT JOIN dbo.RestrictionResults rr ON rr.RestrictionTypeID=rt.RestrictionTypeID AND rr.ApplicationID=@app
ORDER BY rt.RestrictionTypeID", Db.P("@app", applicationId));

    public static void SaveRestrictions(int applicationId, IEnumerable<(int TypeId, bool Found, string Comment)> items)
    {
        foreach (var item in items)
        {
            Db.Execute(@"
IF EXISTS (SELECT 1 FROM dbo.RestrictionResults WHERE ApplicationID=@app AND RestrictionTypeID=@type)
    UPDATE dbo.RestrictionResults SET IsFound=@found, Comment=@comment, CheckedBy=@user, CheckedAt=SYSDATETIME()
    WHERE ApplicationID=@app AND RestrictionTypeID=@type
ELSE
    INSERT INTO dbo.RestrictionResults (ApplicationID, RestrictionTypeID, IsFound, Comment, CheckedBy)
    VALUES (@app, @type, @found, @comment, @user)",
                Db.P("@app", applicationId), Db.P("@type", item.TypeId), Db.P("@found", item.Found),
                Db.P("@comment", Db.ValueOrNull(item.Comment)), Db.P("@user", Session.Current?.UserID ?? 0));
        }
        AuditService.Log("RESTRICTIONS_SAVED", "Applications", applicationId, "Сохранены результаты юридических проверок");
    }
}
