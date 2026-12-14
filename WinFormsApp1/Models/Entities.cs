namespace GAI.Models;

public class Owner
{
    public int OwnerID { get; set; }
    public int OwnerTypeID { get; set; } = 1;
    public int OwnershipTypeID { get; set; } = 1;
    public string FullName { get; set; } = "";
    public DateTime? BirthDate { get; set; }
    public string INN { get; set; } = "";
    public string PassportSeries { get; set; } = "";
    public string PassportNumber { get; set; } = "";
    public string PassportIssuedBy { get; set; } = "";
    public DateTime? PassportIssuedDate { get; set; }
    public string Address { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public string RepresentativeOf { get; set; } = "";
    public string PowerOfAttorneyNumber { get; set; } = "";
    public DateTime? PowerOfAttorneyDate { get; set; }
    public DateTime? PowerOfAttorneyExpiry { get; set; }
    public bool IsActive { get; set; } = true;
    public string OwnerTypeName { get; set; } = "";
    public string OwnershipTypeName { get; set; } = "";
}

public class Vehicle
{
    public int VehicleID { get; set; }
    public string VIN { get; set; } = "";
    public string BodyNumber { get; set; } = "";
    public string ChassisNumber { get; set; } = "";
    public int BrandID { get; set; }
    public int ModelID { get; set; }
    public int? ColorID { get; set; }
    public int? CategoryID { get; set; }
    public int? VehicleTypeID { get; set; }
    public int? ManufactureYear { get; set; }
    public string EngineNumber { get; set; } = "";
    public string RegistrationNumber { get; set; } = "";
    public int? Mileage { get; set; }
    public int? CurrentOwnerID { get; set; }
    public bool IsDisposed { get; set; }
    public string BrandName { get; set; } = "";
    public string ModelName { get; set; } = "";
    public string OwnerName { get; set; } = "";
}

public class LicensePlate
{
    public int PlateID { get; set; }
    public string PlateNumber { get; set; } = "";
    public string RegionCode { get; set; } = "";
    public int PlateTypeID { get; set; }
    public int PlateStatusID { get; set; }
    public int? OwnerID { get; set; }
    public int? VehicleID { get; set; }
    public DateTime? IssueDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public string IssuedBy { get; set; } = "";
    public string Notes { get; set; } = "";
    public string PlateTypeName { get; set; } = "";
    public string PlateStatusName { get; set; } = "";
    public string OwnerName { get; set; } = "";
    public string VehicleDisplay { get; set; } = "";
}

public class Employee
{
    public int UserID { get; set; }
    public string Login { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Position { get; set; } = "";
    public int? DepartmentID { get; set; }
    public string Phone { get; set; } = "";
    public bool IsActive { get; set; } = true;
    public List<int> RoleIDs { get; set; } = new();
    public string RolesText { get; set; } = "";
}

public class Inspection
{
    public int InspectionID { get; set; }
    public int ApplicationID { get; set; }
    public bool? VinMatches { get; set; }
    public bool? MarkingsReadable { get; set; }
    public bool? MarkingsAltered { get; set; }
    public bool? ConstructionChanged { get; set; }
    public bool? ConstructionLegalized { get; set; }
    public string ConstructionDocument { get; set; } = "";
    public bool? MatchesDocuments { get; set; }
    public string Notes { get; set; } = "";
    public DateTime? InspectedAt { get; set; }
}
