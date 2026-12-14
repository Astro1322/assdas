using GAI.Data;
using GAI.Models;

namespace GAI.Services;

public static class InspectionService
{
    public static Inspection Get(int applicationId)
    {
        var t = Db.Query("SELECT * FROM dbo.VehicleInspections WHERE ApplicationID=@a", Db.P("@a", applicationId));
        if (t.Rows.Count == 0) return null;
        var r = t.Rows[0];
        return new Inspection
        {
            InspectionID = Convert.ToInt32(r["InspectionID"]),
            ApplicationID = Convert.ToInt32(r["ApplicationID"]),
            VinMatches = Bit(r["VinMatches"]),
            MarkingsReadable = Bit(r["MarkingsReadable"]),
            MarkingsAltered = Bit(r["MarkingsAltered"]),
            ConstructionChanged = Bit(r["ConstructionChanged"]),
            ConstructionLegalized = Bit(r["ConstructionLegalized"]),
            ConstructionDocument = Convert.ToString(r["ConstructionDocument"]),
            MatchesDocuments = Bit(r["MatchesDocuments"]),
            Notes = Convert.ToString(r["Notes"]),
            InspectedAt = Db.Date(r["InspectedAt"])
        };
    }

    public static void Save(Inspection i)
    {
        Db.Execute(@"
IF EXISTS (SELECT 1 FROM dbo.VehicleInspections WHERE ApplicationID=@app)
    UPDATE dbo.VehicleInspections SET InspectorID=@inspector, VinMatches=@vin, MarkingsReadable=@readable,
           MarkingsAltered=@altered, ConstructionChanged=@construction,
           ConstructionLegalized=@legalized, ConstructionDocument=@document,
           MatchesDocuments=@matches, Notes=@notes, InspectedAt=SYSDATETIME()
    WHERE ApplicationID=@app
ELSE
    INSERT INTO dbo.VehicleInspections (ApplicationID, InspectorID, VinMatches, MarkingsReadable, MarkingsAltered,
           ConstructionChanged, ConstructionLegalized, ConstructionDocument, MatchesDocuments, Notes)
    VALUES (@app, @inspector, @vin, @readable, @altered, @construction, @legalized, @document, @matches, @notes)",
            Db.P("@app", i.ApplicationID), Db.P("@inspector", Session.Current?.UserID ?? 0),
            Db.P("@vin", (object)i.VinMatches ?? DBNull.Value),
            Db.P("@readable", (object)i.MarkingsReadable ?? DBNull.Value),
            Db.P("@altered", (object)i.MarkingsAltered ?? DBNull.Value),
            Db.P("@construction", (object)i.ConstructionChanged ?? DBNull.Value),
            Db.P("@legalized", (object)i.ConstructionLegalized ?? DBNull.Value),
            Db.P("@document", Db.ValueOrNull(i.ConstructionDocument)),
            Db.P("@matches", (object)i.MatchesDocuments ?? DBNull.Value),
            Db.P("@notes", Db.ValueOrNull(i.Notes)));

        AuditService.Log("INSPECTION_SAVED", "Applications", i.ApplicationID, "Сохранены результаты осмотра автомобиля");
    }

    private static bool? Bit(object v) => v is DBNull ? null : Convert.ToBoolean(v);
}
