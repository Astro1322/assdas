using GAI.Data;

namespace GAI.Services;

public class LookupItem
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public override string ToString() => Name;
}

public class DocumentTypeItem : LookupItem
{
    public bool AppliesToOwner { get; set; }
    public bool AppliesToVehicle { get; set; }
    public bool IsMandatory { get; set; }
}

public class VehicleLookupItem : LookupItem
{
    public int OwnerId { get; set; }
}

/// <summary>Чтение справочников.</summary>
public static class LookupService
{
    private static List<LookupItem> Items(string sql, params Microsoft.Data.SqlClient.SqlParameter[] parameters)
    {
        var list = new List<LookupItem>();
        var t = Db.Query(sql, parameters);
        foreach (System.Data.DataRow r in t.Rows)
            list.Add(new LookupItem { Id = Convert.ToInt32(r[0]), Name = Convert.ToString(r[1]) });
        return list;
    }

    private static List<LookupItem> IdName(string table, string order = "Name")
        => Items($"SELECT {IdColumn(table)}, Name FROM dbo.{table} ORDER BY {order}");

    private static string IdColumn(string table) => table switch
    {
        "OwnerTypes" => "OwnerTypeID",
        "OwnershipTypes" => "OwnershipTypeID",
        "VehicleBrands" => "BrandID",
        "VehicleColors" => "ColorID",
        "VehicleCategories" => "CategoryID",
        "VehicleTypes" => "VehicleTypeID",
        "DocumentTypes" => "DocumentTypeID",
        "DocumentStatuses" => "DocumentStatusID",
        "CheckStages" => "StageID",
        "RejectionReasons" => "ReasonID",
        "Roles" => "RoleID",
        "Departments" => "DepartmentID",
        "ApplicationStatuses" => "StatusID",
        "RegistrationActionTypes" => "ActionTypeID",
        "PlateTypes" => "PlateTypeID",
        "PlateStatuses" => "PlateStatusID",
        _ => table + "ID"
    };

    public static List<LookupItem> OwnerTypes() => IdName("OwnerTypes");
    public static List<LookupItem> OwnershipTypes() => IdName("OwnershipTypes");
    public static List<LookupItem> Brands() => IdName("VehicleBrands");
    public static List<LookupItem> Colors() => IdName("VehicleColors");
    public static List<LookupItem> VehicleTypes() => IdName("VehicleTypes");
    public static List<LookupItem> DocumentStatuses() => IdName("DocumentStatuses");
    public static List<LookupItem> RejectionReasons() => IdName("RejectionReasons");
    public static List<LookupItem> Roles() => IdName("Roles");
    public static List<LookupItem> Departments() => IdName("Departments");
    public static List<LookupItem> Statuses() => Items("SELECT StatusID, Name FROM dbo.ApplicationStatuses ORDER BY SortOrder");
    public static List<LookupItem> ActionTypes() => Items("SELECT ActionTypeID, Name FROM dbo.RegistrationActionTypes ORDER BY Name");
    public static List<LookupItem> PlateTypes() => Items("SELECT PlateTypeID, Name FROM dbo.PlateTypes ORDER BY SortOrder");
    public static List<LookupItem> PlateStatuses() => Items("SELECT PlateStatusID, Name FROM dbo.PlateStatuses ORDER BY SortOrder");
    public static List<LookupItem> PaymentStatuses() => Items("SELECT PaymentStatusID, Name FROM dbo.PaymentStatuses ORDER BY Name");

    public static List<LookupItem> Owners(bool includeInactive = false)
    {
        var list = new List<LookupItem>();
        var t = Db.Query(@"
SELECT OwnerID,
       FullName + CASE WHEN PassportNumber IS NULL OR PassportNumber = N''
                       THEN N''
                       ELSE N' — ' + ISNULL(PassportSeries + N' ', N'') + PassportNumber END AS Display
FROM dbo.Owners
WHERE (@all = 1 OR IsActive = 1)
ORDER BY FullName",
            Db.P("@all", includeInactive ? 1 : 0));
        foreach (System.Data.DataRow r in t.Rows)
            list.Add(new LookupItem { Id = Convert.ToInt32(r[0]), Name = Convert.ToString(r[1]) });
        return list;
    }

    public static List<VehicleLookupItem> Vehicles()
    {
        var list = new List<VehicleLookupItem>();
        var t = Db.Query(@"
SELECT v.VehicleID,
       COALESCE(NULLIF(v.RegistrationNumber, N''), NULLIF(v.VIN, N''), N'без номера')
           + N' — ' + b.Name + N' ' + m.Name AS Display,
       v.CurrentOwnerID
FROM dbo.Vehicles v
JOIN dbo.VehicleBrands b ON b.BrandID = v.BrandID
JOIN dbo.VehicleModels m ON m.ModelID = v.ModelID
ORDER BY b.Name, m.Name, v.RegistrationNumber");
        foreach (System.Data.DataRow r in t.Rows)
            list.Add(new VehicleLookupItem
            {
                Id = Convert.ToInt32(r[0]),
                Name = Convert.ToString(r[1]),
                OwnerId = r[2] is DBNull ? 0 : Convert.ToInt32(r[2])
            });
        return list;
    }

    public static List<LookupItem> Categories() =>
        Items("SELECT CategoryID, CASE WHEN Name LIKE Code + N' - %' OR Name LIKE Code + N' — %' " +
              "THEN Name ELSE Code + N' - ' + Name END FROM dbo.VehicleCategories ORDER BY Code");

    public static List<LookupItem> Models(int brandId)
    {
        var list = new List<LookupItem>();
        var t = Db.Query("SELECT ModelID, Name FROM dbo.VehicleModels WHERE BrandID=@b ORDER BY Name", Db.P("@b", brandId));
        foreach (System.Data.DataRow r in t.Rows)
            list.Add(new LookupItem { Id = Convert.ToInt32(r[0]), Name = Convert.ToString(r[1]) });
        return list;
    }

    public static List<DocumentTypeItem> DocumentTypes()
    {
        var list = new List<DocumentTypeItem>();
        var t = Db.Query("SELECT DocumentTypeID, Name, AppliesToOwner, AppliesToVehicle, IsMandatory FROM dbo.DocumentTypes ORDER BY SortOrder");
        foreach (System.Data.DataRow r in t.Rows)
            list.Add(new DocumentTypeItem
            {
                Id = Convert.ToInt32(r[0]),
                Name = Convert.ToString(r[1]),
                AppliesToOwner = Convert.ToBoolean(r[2]),
                AppliesToVehicle = Convert.ToBoolean(r[3]),
                IsMandatory = Convert.ToBoolean(r[4])
            });
        return list;
    }

    public static List<LookupItem> Employees(int departmentId) =>
        Items(@"SELECT u.UserID, u.FullName + N' (' + u.Login + N')'
                FROM dbo.Users u
                WHERE u.IsActive=1 AND u.DepartmentID=@d
                ORDER BY u.FullName", Db.P("@d", departmentId));

    public static List<LookupItem> Employees(bool onlyInspectors = false)
    {
        var sql = @"SELECT u.UserID, u.FullName + N' (' + u.Login + N')'
                    FROM dbo.Users u
                    WHERE u.IsActive=1";
        if (onlyInspectors)
            sql += @" AND EXISTS (SELECT 1 FROM dbo.UserRoles ur JOIN dbo.Roles r ON r.RoleID=ur.RoleID
                                   WHERE ur.UserID=u.UserID AND r.Code='INSPECTOR')";
        sql += " ORDER BY u.FullName";
        return Items(sql);
    }
}
