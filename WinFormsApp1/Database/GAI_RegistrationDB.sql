IF DB_ID('GAI_RegistrationDB') IS NOT NULL
BEGIN
    ALTER DATABASE GAI_RegistrationDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE GAI_RegistrationDB;
END
GO

CREATE DATABASE GAI_RegistrationDB;
GO

ALTER DATABASE GAI_RegistrationDB SET RECOVERY SIMPLE;
GO

USE GAI_RegistrationDB;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
GO

/* =====================================================================
   БЛОК 1. Подразделения, сотрудники и роли
   ===================================================================== */

CREATE TABLE dbo.Departments
(
    DepartmentID   INT IDENTITY(1,1) CONSTRAINT PK_Departments PRIMARY KEY,
    Code           NVARCHAR(20)  NOT NULL,
    Name           NVARCHAR(200) NOT NULL,
    Address        NVARCHAR(400) NULL,
    Phone          NVARCHAR(50)  NULL,
    CONSTRAINT UQ_Departments_Code UNIQUE (Code)
);

CREATE TABLE dbo.Roles
(
    RoleID      INT IDENTITY(1,1) CONSTRAINT PK_Roles PRIMARY KEY,
    Code        NVARCHAR(50)  NOT NULL,
    Name        NVARCHAR(100) NOT NULL,
    Description NVARCHAR(400) NULL,
    CONSTRAINT UQ_Roles_Code UNIQUE (Code)
);

CREATE TABLE dbo.Users
(
    UserID        INT IDENTITY(1,1) CONSTRAINT PK_Users PRIMARY KEY,
    Login         NVARCHAR(50)  NOT NULL,
    PasswordHash  NVARCHAR(500) NOT NULL,
    FullName      NVARCHAR(200) NOT NULL,
    Position      NVARCHAR(150) NULL,
    DepartmentID  INT NULL CONSTRAINT FK_Users_Departments REFERENCES dbo.Departments(DepartmentID),
    Phone         NVARCHAR(50)  NULL,
    IsActive      BIT NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT (1),
    CreatedAt     DATETIME2(0) NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT (SYSDATETIME()),
    LastLoginAt   DATETIME2(0) NULL,
    CONSTRAINT UQ_Users_Login UNIQUE (Login)
);

CREATE TABLE dbo.UserRoles
(
    UserID INT NOT NULL CONSTRAINT FK_UserRoles_Users REFERENCES dbo.Users(UserID) ON DELETE CASCADE,
    RoleID INT NOT NULL CONSTRAINT FK_UserRoles_Roles REFERENCES dbo.Roles(RoleID),
    CONSTRAINT PK_UserRoles PRIMARY KEY (UserID, RoleID)
);

/* =====================================================================
   БЛОК 2. Справочники документов (нужны владельцам и автомобилям)
   ===================================================================== */

CREATE TABLE dbo.DocumentTypes
(
    DocumentTypeID  INT IDENTITY(1,1) CONSTRAINT PK_DocumentTypes PRIMARY KEY,
    Code            NVARCHAR(50)  NOT NULL,
    Name            NVARCHAR(200) NOT NULL,
    AppliesToOwner  BIT NOT NULL CONSTRAINT DF_DocumentTypes_Owner DEFAULT (0),
    AppliesToVehicle BIT NOT NULL CONSTRAINT DF_DocumentTypes_Vehicle DEFAULT (0),
    IsMandatory     BIT NOT NULL CONSTRAINT DF_DocumentTypes_Mandatory DEFAULT (0),
    SortOrder       INT NOT NULL CONSTRAINT DF_DocumentTypes_Sort DEFAULT (0),
    CONSTRAINT UQ_DocumentTypes_Code UNIQUE (Code)
);

CREATE TABLE dbo.DocumentStatuses
(
    DocumentStatusID INT IDENTITY(1,1) CONSTRAINT PK_DocumentStatuses PRIMARY KEY,
    Code             NVARCHAR(30)  NOT NULL,
    Name             NVARCHAR(100) NOT NULL,
    CONSTRAINT UQ_DocumentStatuses_Code UNIQUE (Code)
);

/* =====================================================================
   БЛОК 3. Владельцы транспортных средств
   ===================================================================== */

CREATE TABLE dbo.OwnerTypes
(
    OwnerTypeID INT IDENTITY(1,1) CONSTRAINT PK_OwnerTypes PRIMARY KEY,
    Code        NVARCHAR(30)  NOT NULL,
    Name        NVARCHAR(100) NOT NULL,
    CONSTRAINT UQ_OwnerTypes_Code UNIQUE (Code)
);

CREATE TABLE dbo.OwnershipTypes
(
    OwnershipTypeID INT IDENTITY(1,1) CONSTRAINT PK_OwnershipTypes PRIMARY KEY,
    Code            NVARCHAR(30)  NOT NULL,
    Name            NVARCHAR(100) NOT NULL,
    CONSTRAINT UQ_OwnershipTypes_Code UNIQUE (Code)
);

CREATE TABLE dbo.Owners
(
    OwnerID           INT IDENTITY(1,1) CONSTRAINT PK_Owners PRIMARY KEY,
    OwnerTypeID       INT NOT NULL CONSTRAINT FK_Owners_OwnerTypes REFERENCES dbo.OwnerTypes(OwnerTypeID),
    OwnershipTypeID   INT NOT NULL CONSTRAINT FK_Owners_OwnershipTypes REFERENCES dbo.OwnershipTypes(OwnershipTypeID),
    FullName          NVARCHAR(300) NOT NULL,          -- ФИО или наименование организации
    BirthDate         DATE NULL,
    INN               NVARCHAR(20) NULL,
    PassportSeries    NVARCHAR(10) NULL,
    PassportNumber    NVARCHAR(20) NULL,
    PassportIssuedBy  NVARCHAR(300) NULL,
    PassportIssuedDate DATE NULL,
    Address           NVARCHAR(400) NULL,
    Phone             NVARCHAR(50) NULL,
    Email             NVARCHAR(100) NULL,
    RepresentativeOf  NVARCHAR(300) NULL,
    PowerOfAttorneyNumber NVARCHAR(50) NULL,
    PowerOfAttorneyDate   DATE NULL,
    PowerOfAttorneyExpiry DATE NULL,
    CreatedAt         DATETIME2(0) NOT NULL CONSTRAINT DF_Owners_CreatedAt DEFAULT (SYSDATETIME()),
    CreatedBy         INT NULL CONSTRAINT FK_Owners_Users REFERENCES dbo.Users(UserID),
    IsActive          BIT NOT NULL CONSTRAINT DF_Owners_IsActive DEFAULT (1)
);
CREATE INDEX IX_Owners_FullName ON dbo.Owners(FullName);
CREATE INDEX IX_Owners_Passport ON dbo.Owners(PassportSeries, PassportNumber);
CREATE INDEX IX_Owners_Phone ON dbo.Owners(Phone);

/* =====================================================================
   БЛОК 4. Транспортные средства
   ===================================================================== */

CREATE TABLE dbo.VehicleBrands
(
    BrandID INT IDENTITY(1,1) CONSTRAINT PK_VehicleBrands PRIMARY KEY,
    Name    NVARCHAR(100) NOT NULL,
    CONSTRAINT UQ_VehicleBrands_Name UNIQUE (Name)
);

CREATE TABLE dbo.VehicleModels
(
    ModelID INT IDENTITY(1,1) CONSTRAINT PK_VehicleModels PRIMARY KEY,
    BrandID INT NOT NULL CONSTRAINT FK_VehicleModels_Brands REFERENCES dbo.VehicleBrands(BrandID),
    Name    NVARCHAR(100) NOT NULL,
    CONSTRAINT UQ_VehicleModels_Brand_Name UNIQUE (BrandID, Name)
);

CREATE TABLE dbo.VehicleColors
(
    ColorID INT IDENTITY(1,1) CONSTRAINT PK_VehicleColors PRIMARY KEY,
    Name    NVARCHAR(80) NOT NULL,
    CONSTRAINT UQ_VehicleColors_Name UNIQUE (Name)
);

CREATE TABLE dbo.VehicleCategories
(
    CategoryID INT IDENTITY(1,1) CONSTRAINT PK_VehicleCategories PRIMARY KEY,
    Code       NVARCHAR(10)  NOT NULL,
    Name       NVARCHAR(100) NOT NULL,
    CONSTRAINT UQ_VehicleCategories_Code UNIQUE (Code)
);

CREATE TABLE dbo.VehicleTypes
(
    VehicleTypeID INT IDENTITY(1,1) CONSTRAINT PK_VehicleTypes PRIMARY KEY,
    Name          NVARCHAR(100) NOT NULL,
    CONSTRAINT UQ_VehicleTypes_Name UNIQUE (Name)
);

CREATE TABLE dbo.Vehicles
(
    VehicleID          INT IDENTITY(1,1) CONSTRAINT PK_Vehicles PRIMARY KEY,
    VIN                NVARCHAR(20) NULL,
    BodyNumber         NVARCHAR(40) NULL,
    ChassisNumber      NVARCHAR(40) NULL,
    BrandID            INT NOT NULL CONSTRAINT FK_Vehicles_Brands REFERENCES dbo.VehicleBrands(BrandID),
    ModelID            INT NOT NULL CONSTRAINT FK_Vehicles_Models REFERENCES dbo.VehicleModels(ModelID),
    ColorID            INT NULL CONSTRAINT FK_Vehicles_Colors REFERENCES dbo.VehicleColors(ColorID),
    CategoryID         INT NULL CONSTRAINT FK_Vehicles_Categories REFERENCES dbo.VehicleCategories(CategoryID),
    VehicleTypeID      INT NULL CONSTRAINT FK_Vehicles_Types REFERENCES dbo.VehicleTypes(VehicleTypeID),
    ManufactureYear    INT NULL,
    EngineNumber       NVARCHAR(40) NULL,
    RegistrationNumber NVARCHAR(20) NULL,
    Mileage            INT NULL,
    CurrentOwnerID     INT NULL CONSTRAINT FK_Vehicles_Owners REFERENCES dbo.Owners(OwnerID),
    IsDisposed         BIT NOT NULL CONSTRAINT DF_Vehicles_IsDisposed DEFAULT (0),
    CreatedAt          DATETIME2(0) NOT NULL CONSTRAINT DF_Vehicles_CreatedAt DEFAULT (SYSDATETIME()),
    CreatedBy          INT NULL CONSTRAINT FK_Vehicles_Users REFERENCES dbo.Users(UserID),
    CONSTRAINT CK_Vehicles_Year CHECK (ManufactureYear IS NULL OR ManufactureYear BETWEEN 1900 AND 2100)
);
CREATE UNIQUE INDEX UX_Vehicles_VIN ON dbo.Vehicles(VIN) WHERE VIN IS NOT NULL;
CREATE UNIQUE INDEX UX_Vehicles_RegNumber ON dbo.Vehicles(RegistrationNumber) WHERE RegistrationNumber IS NOT NULL;
CREATE INDEX IX_Vehicles_Owner ON dbo.Vehicles(CurrentOwnerID);
CREATE INDEX IX_Vehicles_BrandModel ON dbo.Vehicles(BrandID, ModelID);

CREATE TABLE dbo.VehicleOwnershipHistory
(
    OwnershipID INT IDENTITY(1,1) CONSTRAINT PK_VehicleOwnershipHistory PRIMARY KEY,
    VehicleID   INT NOT NULL CONSTRAINT FK_VehicleOwnershipHistory_Vehicles REFERENCES dbo.Vehicles(VehicleID) ON DELETE CASCADE,
    OwnerID     INT NOT NULL CONSTRAINT FK_VehicleOwnershipHistory_Owners REFERENCES dbo.Owners(OwnerID),
    FromDate    DATE NOT NULL,
    ToDate      DATE NULL,
    Reason      NVARCHAR(200) NULL,
    CreatedAt   DATETIME2(0) NOT NULL CONSTRAINT DF_VehicleOwnershipHistory_CreatedAt DEFAULT (SYSDATETIME()),
    CONSTRAINT CK_VehicleOwnershipHistory_Period CHECK (ToDate IS NULL OR ToDate >= FromDate)
);
CREATE INDEX IX_VehicleOwnershipHistory_Vehicle ON dbo.VehicleOwnershipHistory(VehicleID, FromDate);
CREATE INDEX IX_VehicleOwnershipHistory_Owner ON dbo.VehicleOwnershipHistory(OwnerID, FromDate);

CREATE TABLE dbo.VehicleDocuments
(
    VehicleDocumentID INT IDENTITY(1,1) CONSTRAINT PK_VehicleDocuments PRIMARY KEY,
    VehicleID         INT NOT NULL CONSTRAINT FK_VehicleDocuments_Vehicles REFERENCES dbo.Vehicles(VehicleID) ON DELETE CASCADE,
    DocumentTypeID    INT NOT NULL CONSTRAINT FK_VehicleDocuments_Types REFERENCES dbo.DocumentTypes(DocumentTypeID),
    Series            NVARCHAR(20) NULL,
    Number            NVARCHAR(30) NULL,
    IssuedBy          NVARCHAR(300) NULL,
    IssuedDate        DATE NULL,
    ExpiryDate        DATE NULL,
    Notes             NVARCHAR(400) NULL
);

CREATE TABLE dbo.VehicleModifications
(
    ModificationID INT IDENTITY(1,1) CONSTRAINT PK_VehicleModifications PRIMARY KEY,
    VehicleID      INT NOT NULL CONSTRAINT FK_VehicleModifications_Vehicles REFERENCES dbo.Vehicles(VehicleID) ON DELETE CASCADE,
    Description    NVARCHAR(500) NOT NULL,
    DocumentNumber NVARCHAR(50) NULL,
    RegisteredAt   DATE NULL,
    IsApproved     BIT NOT NULL CONSTRAINT DF_VehicleModifications_Approved DEFAULT (0)
);

/* =====================================================================
   БЛОК 5. Государственные регистрационные знаки
   ===================================================================== */

CREATE TABLE dbo.PlateTypes
(
    PlateTypeID INT IDENTITY(1,1) CONSTRAINT PK_PlateTypes PRIMARY KEY,
    Code        NVARCHAR(30)  NOT NULL,
    Name        NVARCHAR(100) NOT NULL,
    SortOrder   INT NOT NULL CONSTRAINT DF_PlateTypes_SortOrder DEFAULT (10),
    CONSTRAINT UQ_PlateTypes_Code UNIQUE (Code)
);

CREATE TABLE dbo.PlateStatuses
(
    PlateStatusID INT IDENTITY(1,1) CONSTRAINT PK_PlateStatuses PRIMARY KEY,
    Code          NVARCHAR(30)  NOT NULL,
    Name          NVARCHAR(100) NOT NULL,
    SortOrder     INT NOT NULL CONSTRAINT DF_PlateStatuses_SortOrder DEFAULT (10),
    IsFinal       BIT NOT NULL CONSTRAINT DF_PlateStatuses_IsFinal DEFAULT (0),
    CONSTRAINT UQ_PlateStatuses_Code UNIQUE (Code)
);

CREATE TABLE dbo.LicensePlates
(
    PlateID       INT IDENTITY(1,1) CONSTRAINT PK_LicensePlates PRIMARY KEY,
    PlateNumber   NVARCHAR(20)  NOT NULL,             -- номер без кода региона, например 1234 AB
    RegionCode    NVARCHAR(5)   NOT NULL CONSTRAINT DF_LicensePlates_Region DEFAULT (N''),
    PlateTypeID   INT NOT NULL CONSTRAINT FK_LicensePlates_Types REFERENCES dbo.PlateTypes(PlateTypeID),
    PlateStatusID INT NOT NULL CONSTRAINT FK_LicensePlates_Statuses REFERENCES dbo.PlateStatuses(PlateStatusID),
    OwnerID       INT NULL CONSTRAINT FK_LicensePlates_Owners REFERENCES dbo.Owners(OwnerID),
    VehicleID     INT NULL CONSTRAINT FK_LicensePlates_Vehicles REFERENCES dbo.Vehicles(VehicleID),
    IssueDate     DATE NULL,
    ExpiryDate    DATE NULL,
    IssuedBy      NVARCHAR(300) NULL,
    Notes         NVARCHAR(500) NULL,
    CreatedAt     DATETIME2(0) NOT NULL CONSTRAINT DF_LicensePlates_CreatedAt DEFAULT (SYSDATETIME()),
    CreatedBy     INT NULL CONSTRAINT FK_LicensePlates_Users REFERENCES dbo.Users(UserID),
    CONSTRAINT CK_LicensePlates_Target CHECK (OwnerID IS NOT NULL OR VehicleID IS NOT NULL),
    CONSTRAINT CK_LicensePlates_Dates CHECK (ExpiryDate IS NULL OR IssueDate IS NULL OR ExpiryDate >= IssueDate)
);
CREATE UNIQUE INDEX UX_LicensePlates_Number ON dbo.LicensePlates(PlateNumber, RegionCode);
CREATE INDEX IX_LicensePlates_Owner ON dbo.LicensePlates(OwnerID);
CREATE INDEX IX_LicensePlates_Vehicle ON dbo.LicensePlates(VehicleID);
CREATE INDEX IX_LicensePlates_Status ON dbo.LicensePlates(PlateStatusID);

/* =====================================================================
   БЛОК 6. Документы (карточки и файлы)
   ===================================================================== */

CREATE TABLE dbo.Documents
(
    DocumentID       INT IDENTITY(1,1) CONSTRAINT PK_Documents PRIMARY KEY,
    DocumentTypeID   INT NOT NULL CONSTRAINT FK_Documents_Types REFERENCES dbo.DocumentTypes(DocumentTypeID),
    DocumentStatusID INT NOT NULL CONSTRAINT FK_Documents_Statuses REFERENCES dbo.DocumentStatuses(DocumentStatusID),
    OwnerID          INT NULL CONSTRAINT FK_Documents_Owners REFERENCES dbo.Owners(OwnerID),
    VehicleID        INT NULL CONSTRAINT FK_Documents_Vehicles REFERENCES dbo.Vehicles(VehicleID),
    DocumentNumber   NVARCHAR(50) NULL,
    Series           NVARCHAR(20) NULL,
    IssuedBy         NVARCHAR(300) NULL,
    IssuedDate       DATE NULL,
    ExpiryDate       DATE NULL,
    Notes            NVARCHAR(400) NULL,
    UploadedBy       INT NULL CONSTRAINT FK_Documents_Users REFERENCES dbo.Users(UserID),
    UploadedAt       DATETIME2(0) NOT NULL CONSTRAINT DF_Documents_UploadedAt DEFAULT (SYSDATETIME()),
    CONSTRAINT CK_Documents_Target CHECK (OwnerID IS NOT NULL OR VehicleID IS NOT NULL)
);
CREATE INDEX IX_Documents_Owner ON dbo.Documents(OwnerID);
CREATE INDEX IX_Documents_Vehicle ON dbo.Documents(VehicleID);

CREATE TABLE dbo.DocumentFiles
(
    FileID       INT IDENTITY(1,1) CONSTRAINT PK_DocumentFiles PRIMARY KEY,
    DocumentID   INT NOT NULL CONSTRAINT FK_DocumentFiles_Documents REFERENCES dbo.Documents(DocumentID) ON DELETE CASCADE,
    FileName     NVARCHAR(300) NOT NULL,
    FilePath     NVARCHAR(1000) NOT NULL,
    ContentType  NVARCHAR(100) NULL,
    FileSize     BIGINT NULL,
    UploadedAt   DATETIME2(0) NOT NULL CONSTRAINT DF_DocumentFiles_UploadedAt DEFAULT (SYSDATETIME())
);

/* =====================================================================
   БЛОК 6. Заявления на регистрацию
   ===================================================================== */

CREATE TABLE dbo.ApplicationStatuses
(
    StatusID   INT IDENTITY(1,1) CONSTRAINT PK_ApplicationStatuses PRIMARY KEY,
    Code       NVARCHAR(40)  NOT NULL,
    Name       NVARCHAR(100) NOT NULL,
    SortOrder  INT NOT NULL CONSTRAINT DF_ApplicationStatuses_Sort DEFAULT (0),
    IsFinal    BIT NOT NULL CONSTRAINT DF_ApplicationStatuses_Final DEFAULT (0),
    IsLocked   BIT NOT NULL CONSTRAINT DF_ApplicationStatuses_Locked DEFAULT (0),
    CONSTRAINT UQ_ApplicationStatuses_Code UNIQUE (Code)
);

CREATE TABLE dbo.RegistrationActionTypes
(
    ActionTypeID INT IDENTITY(1,1) CONSTRAINT PK_RegistrationActionTypes PRIMARY KEY,
    Code         NVARCHAR(40)  NOT NULL,
    Name         NVARCHAR(150) NOT NULL,
    CONSTRAINT UQ_RegistrationActionTypes_Code UNIQUE (Code)
);

CREATE TABLE dbo.Applications
(
    ApplicationID    INT IDENTITY(1,1) CONSTRAINT PK_Applications PRIMARY KEY,
    ApplicationNumber NVARCHAR(30) NOT NULL,
    OwnerID          INT NOT NULL CONSTRAINT FK_Applications_Owners REFERENCES dbo.Owners(OwnerID),
    VehicleID        INT NOT NULL CONSTRAINT FK_Applications_Vehicles REFERENCES dbo.Vehicles(VehicleID),
    OperatorID       INT NOT NULL CONSTRAINT FK_Applications_Operator REFERENCES dbo.Users(UserID),
    InspectorID      INT NULL CONSTRAINT FK_Applications_Inspector REFERENCES dbo.Users(UserID),
    StatusID         INT NOT NULL CONSTRAINT FK_Applications_Statuses REFERENCES dbo.ApplicationStatuses(StatusID),
    ActionTypeID     INT NOT NULL CONSTRAINT FK_Applications_ActionTypes REFERENCES dbo.RegistrationActionTypes(ActionTypeID),
    ApplicationDate  DATE NOT NULL CONSTRAINT DF_Applications_Date DEFAULT (CAST(SYSDATETIME() AS DATE)),
    Comment          NVARCHAR(500) NULL,
    SubmittedAt      DATETIME2(0) NULL,
    DecidedAt        DATETIME2(0) NULL,
    CreatedAt        DATETIME2(0) NOT NULL CONSTRAINT DF_Applications_CreatedAt DEFAULT (SYSDATETIME()),
    UpdatedAt        DATETIME2(0) NOT NULL CONSTRAINT DF_Applications_UpdatedAt DEFAULT (SYSDATETIME()),
    CONSTRAINT UQ_Applications_Number UNIQUE (ApplicationNumber)
);
CREATE INDEX IX_Applications_Status ON dbo.Applications(StatusID);
CREATE INDEX IX_Applications_Date ON dbo.Applications(ApplicationDate);
CREATE INDEX IX_Applications_Operator ON dbo.Applications(OperatorID);
CREATE INDEX IX_Applications_Inspector ON dbo.Applications(InspectorID);
CREATE INDEX IX_Applications_Vehicle ON dbo.Applications(VehicleID);

CREATE TABLE dbo.ApplicationDocuments
(
    ApplicationID INT NOT NULL CONSTRAINT FK_ApplicationDocuments_Applications REFERENCES dbo.Applications(ApplicationID) ON DELETE CASCADE,
    DocumentID    INT NOT NULL CONSTRAINT FK_ApplicationDocuments_Documents REFERENCES dbo.Documents(DocumentID),
    CONSTRAINT PK_ApplicationDocuments PRIMARY KEY (ApplicationID, DocumentID)
);

CREATE TABLE dbo.ApplicationHistory
(
    HistoryID    INT IDENTITY(1,1) CONSTRAINT PK_ApplicationHistory PRIMARY KEY,
    ApplicationID INT NOT NULL CONSTRAINT FK_ApplicationHistory_Applications REFERENCES dbo.Applications(ApplicationID) ON DELETE CASCADE,
    OldStatusID  INT NULL CONSTRAINT FK_ApplicationHistory_OldStatus REFERENCES dbo.ApplicationStatuses(StatusID),
    NewStatusID  INT NOT NULL CONSTRAINT FK_ApplicationHistory_NewStatus REFERENCES dbo.ApplicationStatuses(StatusID),
    ChangedBy    INT NOT NULL CONSTRAINT FK_ApplicationHistory_Users REFERENCES dbo.Users(UserID),
    ChangedAt    DATETIME2(0) NOT NULL CONSTRAINT DF_ApplicationHistory_ChangedAt DEFAULT (SYSDATETIME()),
    Comment      NVARCHAR(500) NULL
);
CREATE INDEX IX_ApplicationHistory_Application ON dbo.ApplicationHistory(ApplicationID);

CREATE TABLE dbo.ApplicationAssignments
(
    AssignmentID  INT IDENTITY(1,1) CONSTRAINT PK_ApplicationAssignments PRIMARY KEY,
    ApplicationID INT NOT NULL CONSTRAINT FK_ApplicationAssignments_Applications REFERENCES dbo.Applications(ApplicationID) ON DELETE CASCADE,
    InspectorID   INT NOT NULL CONSTRAINT FK_ApplicationAssignments_Inspector REFERENCES dbo.Users(UserID),
    AssignedBy    INT NOT NULL CONSTRAINT FK_ApplicationAssignments_AssignedBy REFERENCES dbo.Users(UserID),
    AssignedAt    DATETIME2(0) NOT NULL CONSTRAINT DF_ApplicationAssignments_AssignedAt DEFAULT (SYSDATETIME())
);

/* =====================================================================
   БЛОК 7. Проверки
   ===================================================================== */

CREATE TABLE dbo.CheckStages
(
    StageID   INT IDENTITY(1,1) CONSTRAINT PK_CheckStages PRIMARY KEY,
    Code      NVARCHAR(30)  NOT NULL,
    Name      NVARCHAR(100) NOT NULL,
    SortOrder INT NOT NULL CONSTRAINT DF_CheckStages_Sort DEFAULT (0),
    CONSTRAINT UQ_CheckStages_Code UNIQUE (Code)
);

CREATE TABLE dbo.CheckResultValues
(
    ResultCode NVARCHAR(30)  NOT NULL CONSTRAINT PK_CheckResultValues PRIMARY KEY,
    Name       NVARCHAR(100) NOT NULL,
    SortOrder  INT NOT NULL CONSTRAINT DF_CheckResultValues_Sort DEFAULT (0),
    IsNegative BIT NOT NULL CONSTRAINT DF_CheckResultValues_Negative DEFAULT (0)
);

CREATE TABLE dbo.CheckTypes
(
    CheckTypeID INT IDENTITY(1,1) CONSTRAINT PK_CheckTypes PRIMARY KEY,
    Code        NVARCHAR(50)  NOT NULL,
    Name        NVARCHAR(200) NOT NULL,
    StageID     INT NOT NULL CONSTRAINT FK_CheckTypes_Stages REFERENCES dbo.CheckStages(StageID),
    Category    NVARCHAR(30) NOT NULL CONSTRAINT DF_CheckTypes_Category DEFAULT (N'Документы'),
    IsMandatory BIT NOT NULL CONSTRAINT DF_CheckTypes_Mandatory DEFAULT (1),
    SortOrder   INT NOT NULL CONSTRAINT DF_CheckTypes_Sort DEFAULT (0),
    CONSTRAINT UQ_CheckTypes_Code UNIQUE (Code)
);

CREATE TABLE dbo.CheckResults
(
    CheckResultID INT IDENTITY(1,1) CONSTRAINT PK_CheckResults PRIMARY KEY,
    ApplicationID INT NOT NULL CONSTRAINT FK_CheckResults_Applications REFERENCES dbo.Applications(ApplicationID) ON DELETE CASCADE,
    CheckTypeID   INT NOT NULL CONSTRAINT FK_CheckResults_Types REFERENCES dbo.CheckTypes(CheckTypeID),
    StageID       INT NOT NULL CONSTRAINT FK_CheckResults_Stages REFERENCES dbo.CheckStages(StageID),
    EmployeeID    INT NOT NULL CONSTRAINT FK_CheckResults_Users REFERENCES dbo.Users(UserID),
    ResultCode    NVARCHAR(30) NOT NULL CONSTRAINT FK_CheckResults_Values REFERENCES dbo.CheckResultValues(ResultCode),
    Comment       NVARCHAR(500) NULL,
    CheckDate     DATETIME2(0) NOT NULL CONSTRAINT DF_CheckResults_Date DEFAULT (SYSDATETIME()),
    CONSTRAINT UQ_CheckResults_App_Type UNIQUE (ApplicationID, CheckTypeID)
);
CREATE INDEX IX_CheckResults_App ON dbo.CheckResults(ApplicationID);

CREATE TABLE dbo.RejectionReasons
(
    ReasonID INT IDENTITY(1,1) CONSTRAINT PK_RejectionReasons PRIMARY KEY,
    Code     NVARCHAR(50)  NOT NULL,
    Name     NVARCHAR(300) NOT NULL,
    IsActive BIT NOT NULL CONSTRAINT DF_RejectionReasons_Active DEFAULT (1),
    CONSTRAINT UQ_RejectionReasons_Code UNIQUE (Code)
);

/* =====================================================================
   БЛОК 8. Осмотр и решения инспектора
   ===================================================================== */

CREATE TABLE dbo.VehicleInspections
(
    InspectionID       INT IDENTITY(1,1) CONSTRAINT PK_VehicleInspections PRIMARY KEY,
    ApplicationID      INT NOT NULL CONSTRAINT FK_VehicleInspections_Applications REFERENCES dbo.Applications(ApplicationID) ON DELETE CASCADE,
    InspectorID        INT NOT NULL CONSTRAINT FK_VehicleInspections_Users REFERENCES dbo.Users(UserID),
    VinMatches         BIT NULL,
    MarkingsReadable   BIT NULL,
    MarkingsAltered    BIT NULL,
    ConstructionChanged BIT NULL,
    ConstructionLegalized BIT NULL,
    ConstructionDocument NVARCHAR(150) NULL,
    MatchesDocuments   BIT NULL,
    Notes              NVARCHAR(1000) NULL,
    InspectedAt        DATETIME2(0) NOT NULL CONSTRAINT DF_VehicleInspections_Date DEFAULT (SYSDATETIME()),
    CONSTRAINT UQ_VehicleInspections_Application UNIQUE (ApplicationID)
);

CREATE TABLE dbo.InspectionFindings
(
    FindingID    INT IDENTITY(1,1) CONSTRAINT PK_InspectionFindings PRIMARY KEY,
    InspectionID INT NOT NULL CONSTRAINT FK_InspectionFindings_Inspections REFERENCES dbo.VehicleInspections(InspectionID) ON DELETE CASCADE,
    Description  NVARCHAR(500) NOT NULL,
    Severity     NVARCHAR(30) NOT NULL CONSTRAINT DF_InspectionFindings_Severity DEFAULT (N'Замечание')
);

CREATE TABLE dbo.ApplicationDecisions
(
    DecisionID      INT IDENTITY(1,1) CONSTRAINT PK_ApplicationDecisions PRIMARY KEY,
    ApplicationID   INT NOT NULL CONSTRAINT FK_ApplicationDecisions_Applications REFERENCES dbo.Applications(ApplicationID) ON DELETE CASCADE,
    InspectorID     INT NOT NULL CONSTRAINT FK_ApplicationDecisions_Users REFERENCES dbo.Users(UserID),
    DecisionType    NVARCHAR(20) NOT NULL,
    DecisionDate    DATETIME2(0) NOT NULL CONSTRAINT DF_ApplicationDecisions_Date DEFAULT (SYSDATETIME()),
    DecisionComment NVARCHAR(1000) NULL,
    CONSTRAINT UQ_ApplicationDecisions_Application UNIQUE (ApplicationID),
    CONSTRAINT CK_ApplicationDecisions_Type CHECK (DecisionType IN ('APPROVE','REJECT','RETURN'))
);

CREATE TABLE dbo.DecisionReasons
(
    DecisionReasonID INT IDENTITY(1,1) CONSTRAINT PK_DecisionReasons PRIMARY KEY,
    DecisionID       INT NOT NULL CONSTRAINT FK_DecisionReasons_Decisions REFERENCES dbo.ApplicationDecisions(DecisionID) ON DELETE CASCADE,
    ReasonID         INT NOT NULL CONSTRAINT FK_DecisionReasons_Reasons REFERENCES dbo.RejectionReasons(ReasonID),
    Comment          NVARCHAR(300) NULL
);

/* =====================================================================
   БЛОК 9. Платежи и ограничения
   ===================================================================== */

CREATE TABLE dbo.PaymentTypes
(
    PaymentTypeID INT IDENTITY(1,1) CONSTRAINT PK_PaymentTypes PRIMARY KEY,
    Name          NVARCHAR(150) NOT NULL,
    DefaultAmount DECIMAL(12,2) NULL
);

CREATE TABLE dbo.PaymentStatuses
(
    PaymentStatusID INT IDENTITY(1,1) CONSTRAINT PK_PaymentStatuses PRIMARY KEY,
    Code            NVARCHAR(30)  NOT NULL,
    Name            NVARCHAR(100) NOT NULL,
    CONSTRAINT UQ_PaymentStatuses_Code UNIQUE (Code)
);

CREATE TABLE dbo.Payments
(
    PaymentID       INT IDENTITY(1,1) CONSTRAINT PK_Payments PRIMARY KEY,
    ApplicationID   INT NOT NULL CONSTRAINT FK_Payments_Applications REFERENCES dbo.Applications(ApplicationID) ON DELETE CASCADE,
    PaymentTypeID   INT NOT NULL CONSTRAINT FK_Payments_Types REFERENCES dbo.PaymentTypes(PaymentTypeID),
    PaymentStatusID INT NOT NULL CONSTRAINT FK_Payments_Statuses REFERENCES dbo.PaymentStatuses(PaymentStatusID),
    Amount          DECIMAL(12,2) NOT NULL,
    ReceiptNumber   NVARCHAR(50) NULL,
    PaidAt          DATETIME2(0) NULL,
    Comment         NVARCHAR(300) NULL
);

CREATE TABLE dbo.RestrictionTypes
(
    RestrictionTypeID INT IDENTITY(1,1) CONSTRAINT PK_RestrictionTypes PRIMARY KEY,
    Name              NVARCHAR(150) NOT NULL,
    Description       NVARCHAR(300) NULL
);

CREATE TABLE dbo.RestrictionResults
(
    RestrictionResultID INT IDENTITY(1,1) CONSTRAINT PK_RestrictionResults PRIMARY KEY,
    ApplicationID       INT NOT NULL CONSTRAINT FK_RestrictionResults_Applications REFERENCES dbo.Applications(ApplicationID) ON DELETE CASCADE,
    RestrictionTypeID   INT NOT NULL CONSTRAINT FK_RestrictionResults_Types REFERENCES dbo.RestrictionTypes(RestrictionTypeID),
    IsFound             BIT NOT NULL CONSTRAINT DF_RestrictionResults_Found DEFAULT (0),
    Comment             NVARCHAR(300) NULL,
    CheckedBy           INT NOT NULL CONSTRAINT FK_RestrictionResults_Users REFERENCES dbo.Users(UserID),
    CheckedAt           DATETIME2(0) NOT NULL CONSTRAINT DF_RestrictionResults_Date DEFAULT (SYSDATETIME())
);

/* =====================================================================
   БЛОК 10. Аудит и отчётность
   ===================================================================== */

CREATE TABLE dbo.AuditLog
(
    AuditID   BIGINT IDENTITY(1,1) CONSTRAINT PK_AuditLog PRIMARY KEY,
    UserID    INT NULL CONSTRAINT FK_AuditLog_Users REFERENCES dbo.Users(UserID),
    UserLogin NVARCHAR(50) NULL,
    Action    NVARCHAR(100) NOT NULL,
    Entity    NVARCHAR(100) NULL,
    EntityID  NVARCHAR(50) NULL,
    Details   NVARCHAR(2000) NULL,
    CreatedAt DATETIME2(0) NOT NULL CONSTRAINT DF_AuditLog_Date DEFAULT (SYSDATETIME())
);
CREATE INDEX IX_AuditLog_Date ON dbo.AuditLog(CreatedAt DESC);
CREATE INDEX IX_AuditLog_User ON dbo.AuditLog(UserID);

CREATE TABLE dbo.ReportTemplates
(
    TemplateID  INT IDENTITY(1,1) CONSTRAINT PK_ReportTemplates PRIMARY KEY,
    Name        NVARCHAR(200) NOT NULL,
    ReportType  NVARCHAR(50)  NOT NULL,
    CreatedBy   INT NULL CONSTRAINT FK_ReportTemplates_Users REFERENCES dbo.Users(UserID),
    IsShared    BIT NOT NULL CONSTRAINT DF_ReportTemplates_Shared DEFAULT (0),
    CreatedAt   DATETIME2(0) NOT NULL CONSTRAINT DF_ReportTemplates_Date DEFAULT (SYSDATETIME())
);

CREATE TABLE dbo.ReportParameters
(
    ParameterID INT IDENTITY(1,1) CONSTRAINT PK_ReportParameters PRIMARY KEY,
    TemplateID  INT NOT NULL CONSTRAINT FK_ReportParameters_Templates REFERENCES dbo.ReportTemplates(TemplateID) ON DELETE CASCADE,
    Name        NVARCHAR(100) NOT NULL,
    Value       NVARCHAR(400) NULL
);

CREATE TABLE dbo.ReportColumns
(
    ColumnID   INT IDENTITY(1,1) CONSTRAINT PK_ReportColumns PRIMARY KEY,
    TemplateID INT NOT NULL CONSTRAINT FK_ReportColumns_Templates REFERENCES dbo.ReportTemplates(TemplateID) ON DELETE CASCADE,
    ColumnName NVARCHAR(100) NOT NULL,
    IsVisible  BIT NOT NULL CONSTRAINT DF_ReportColumns_Visible DEFAULT (1),
    SortOrder  INT NOT NULL CONSTRAINT DF_ReportColumns_Sort DEFAULT (0)
);

CREATE TABLE dbo.ReportHistory
(
    ReportHistoryID INT IDENTITY(1,1) CONSTRAINT PK_ReportHistory PRIMARY KEY,
    TemplateID      INT NULL CONSTRAINT FK_ReportHistory_Templates REFERENCES dbo.ReportTemplates(TemplateID),
    ReportType      NVARCHAR(50) NOT NULL,
    ParametersJson  NVARCHAR(2000) NULL,
    RowCnt          INT NULL,
    CreatedBy       INT NULL CONSTRAINT FK_ReportHistory_Users REFERENCES dbo.Users(UserID),
    CreatedAt       DATETIME2(0) NOT NULL CONSTRAINT DF_ReportHistory_Date DEFAULT (SYSDATETIME())
);

/* =====================================================================
   СПРАВОЧНИКИ — НАЧАЛЬНОЕ ЗАПОЛНЕНИЕ
   ===================================================================== */

INSERT INTO dbo.Departments (Code, Name, Address, Phone) VALUES
 (N'GAI-C', N'Центральное МРЭО ГАИ', N'г. Москва, ул. Центральная, 1', N'+7 495 100-00-01'),
 (N'GAI-N', N'Северное МРЭО ГАИ',    N'г. Москва, ул. Северная, 25',   N'+7 495 100-00-02'),
 (N'GAI-S', N'Южное МРЭО ГАИ',       N'г. Москва, ул. Южная, 14',      N'+7 495 100-00-03');

INSERT INTO dbo.Roles (Code, Name, Description) VALUES
 (N'ADMIN',     N'Администратор', N'Полный доступ: сотрудники, справочники, данные и отчёты'),
 (N'OPERATOR',  N'Оператор',      N'Приём заявлений, владельцы, транспорт, документы, предварительные проверки'),
 (N'INSPECTOR', N'Инспектор',     N'Финальные проверки, осмотр, решения по заявлениям'),
 (N'MANAGER',   N'Руководитель',  N'Просмотр данных и отчётов');

INSERT INTO dbo.Users (Login, PasswordHash, FullName, Position, DepartmentID, Phone) VALUES
 (N'admin',     N'PBKDF2$100000$MoE+XdND1p+pcb4JbEkQ4A==$VhWGOf8p6ouE7Y9OEV9EyNNgKdwatGRlPLvUCZNtfs8=', N'Администратор системы',  N'Администратор БД',     1, N'+7 495 100-00-01'),
 (N'operator',  N'PBKDF2$100000$vvO179TsO8nKECq1HJXIng==$XDwpdffaP2/Yw5gRz0oGjPQj8epXesCoih3C0BsG5gw=', N'Иванов Иван Иванович',   N'Оператор ГАИ',         1, N'+7 495 100-00-02'),
 (N'inspector', N'PBKDF2$100000$V0XOzoo3C70j53zC5wpS6g==$rF6iMOiYZ1LERssPohLIPLYSFNRKoQRhM0GRglIgJ2s=', N'Петров Пётр Петрович',   N'Инспектор ГАИ',        1, N'+7 495 100-00-03'),
 (N'manager',   N'PBKDF2$100000$/770ZmjwQjnrTbz0Q/wdsQ==$7Vq+XK3hi+FXi/Kxj/wvrJr8Oc1eGqjYKTPqmTVbV+c=', N'Сидоров Сергей Сергеевич', N'Руководитель подразделения', 1, N'+7 495 100-00-04');

INSERT INTO dbo.UserRoles (UserID, RoleID) VALUES (1,1),(2,2),(3,3),(4,4);

INSERT INTO dbo.OwnerTypes (Code, Name) VALUES (N'PERSON', N'Физическое лицо'), (N'ORG', N'Юридическое лицо');
INSERT INTO dbo.OwnershipTypes (Code, Name) VALUES (N'OWNER', N'Собственник'), (N'REP', N'Представитель');

INSERT INTO dbo.DocumentTypes (Code, Name, AppliesToOwner, AppliesToVehicle, IsMandatory, SortOrder) VALUES
 (N'OWNER_PASSPORT', N'Паспорт владельца',                    1,0,1,10),
 (N'POWER_OF_ATTORNEY', N'Доверенность',                       1,0,0,20),
 (N'PTS',            N'ПТС / ЭПТС',                            0,1,1,30),
 (N'PURCHASE_CONTRACT', N'Договор купли-продажи',              0,1,1,40),
 (N'GIFT_CONTRACT',  N'Договор дарения',                       0,1,0,50),
 (N'INHERITANCE',    N'Свидетельство о наследстве',            0,1,0,60),
 (N'OSAGO',          N'ОСАГО',                                 0,1,1,70),
 (N'DIAGNOSTIC_CARD',N'Диагностическая карта',                 0,1,1,80),
 (N'STATE_FEE',      N'Квитанция госпошлины',                  0,1,1,90),
 (N'CONVERSION',     N'Документы о переоборудовании',          0,1,0,100),
 (N'CONSTRUCTION_SAFETY', N'Документы о безопасности конструкции', 0,1,0,110),
 (N'APPLICATION',    N'Заявление',                             0,1,0,120);

INSERT INTO dbo.DocumentStatuses (Code, Name) VALUES
 (N'UPLOADED', N'Загружен'), (N'VERIFIED', N'Проверен'), (N'REJECTED', N'Отклонён');

INSERT INTO dbo.VehicleBrands (Name) VALUES
 (N'Toyota'), (N'Volkswagen'), (N'Kia'), (N'Hyundai'), (N'Lada'), (N'BMW');

INSERT INTO dbo.VehicleModels (BrandID, Name) VALUES
 (1,N'Camry'), (1,N'Corolla'), (1,N'RAV4'),
 (2,N'Passat'), (2,N'Polo'), (2,N'Tiguan'),
 (3,N'Rio'), (3,N'Sportage'),
 (4,N'Solaris'), (4,N'Tucson'),
 (5,N'Vesta'), (5,N'Granta'),
 (6,N'320i'), (6,N'X5');

INSERT INTO dbo.VehicleColors (Name) VALUES
 (N'Белый'), (N'Чёрный'), (N'Серебристый'), (N'Серый'), (N'Синий'), (N'Красный'), (N'Зелёный'), (N'Коричневый');

INSERT INTO dbo.VehicleCategories (Code, Name) VALUES
 (N'A', N'Мотоциклы'), (N'B', N'Легковые автомобили'), (N'BE', N'Легковые с прицепом'),
 (N'C', N'Грузовые автомобили'), (N'D', N'Автобусы'), (N'M1', N'Пассажирские');

INSERT INTO dbo.VehicleTypes (Name) VALUES
 (N'Легковой автомобиль'), (N'Грузовой автомобиль'), (N'Автобус'), (N'Мототранспорт'), (N'Прицеп');

INSERT INTO dbo.PlateTypes (Code, Name, SortOrder) VALUES
 (N'STANDARD',   N'Стандартный (легковой)',          10),
 (N'MOTORCYCLE', N'Мотоциклетный',                   20),
 (N'TRANSIT',    N'Транзитный',                      30),
 (N'TRAILER',    N'Прицепной',                       40),
 (N'SPECIAL',    N'Специальный',                     50),
 (N'PERSONAL',   N'Персональный (за владельцем)',    60);

INSERT INTO dbo.PlateStatuses (Code, Name, SortOrder, IsFinal) VALUES
 (N'ISSUED',    N'Выдан',          10, 0),
 (N'ASSIGNED',  N'Закреплён',      20, 0),
 (N'WITHDRAWN', N'Изъят',          30, 1),
 (N'LOST',      N'Утерян',         40, 1),
 (N'DISPOSED',  N'Утилизирован',   50, 1),
 (N'ANNULLED',  N'Аннулирован',    60, 1);

INSERT INTO dbo.ApplicationStatuses (Code, Name, SortOrder, IsFinal, IsLocked) VALUES
 (N'IN_WORK',    N'В работе',                 10, 0, 0),
 (N'INSPECTION', N'На финальной проверке',    20, 0, 1),
 (N'APPROVED',   N'Одобрено',                 30, 1, 1),
 (N'REJECTED',   N'Отказано',                 40, 1, 1),
 (N'WITHDRAWN',  N'Отозвано',                 50, 1, 1);

INSERT INTO dbo.RegistrationActionTypes (Code, Name) VALUES
 (N'INITIAL',   N'Первичная регистрация'),
 (N'CHANGE',    N'Изменение регистрационных данных'),
 (N'RE_REGISTER', N'Перерегистрация'),
 (N'RESTORE',   N'Восстановление регистрационного учёта');

INSERT INTO dbo.CheckStages (Code, Name, SortOrder) VALUES
 (N'OPERATOR',  N'Предварительная проверка (оператор)', 10),
 (N'INSPECTOR', N'Финальная проверка (инспектор)',      20);

INSERT INTO dbo.CheckResultValues (ResultCode, Name, SortOrder, IsNegative) VALUES
 (N'NOT_CHECKED', N'Не проверено',                  10, 0),
 (N'OK',          N'Соответствует',                 20, 0),
 (N'FAIL',        N'Не соответствует',              30, 1),
 (N'EXTRA',       N'Требует дополнительной проверки', 40, 1),
 (N'NA',          N'Неприменимо',                   50, 0);

INSERT INTO dbo.CheckTypes (Code, Name, StageID, Category, IsMandatory, SortOrder) VALUES
 (N'OP_PASSPORT',   N'Паспорт владельца',              1, N'Документы', 1, 10),
 (N'OP_POA',        N'Доверенность представителя',     1, N'Документы', 0, 20),
 (N'OP_PTS',        N'ПТС / ЭПТС',                     1, N'Документы', 1, 30),
 (N'OP_CONTRACT',   N'Договор приобретения',           1, N'Документы', 1, 40),
 (N'OP_OSAGO',      N'ОСАГО',                          1, N'Документы', 1, 50),
 (N'OP_DIAG',       N'Диагностическая карта',          1, N'Документы', 1, 60),
 (N'OP_FEE',        N'Квитанция госпошлины',           1, N'Документы', 1, 70),
 (N'OP_CONVERSION', N'Документы на переоборудование',  1, N'Документы', 0, 80),
 (N'IN_VIN',        N'Соответствие VIN',               2, N'Автомобиль', 1, 10),
 (N'IN_BODY',       N'Соответствие номера кузова',     2, N'Автомобиль', 1, 20),
 (N'IN_CHASSIS',    N'Соответствие номера шасси',      2, N'Автомобиль', 0, 30),
 (N'IN_BRAND_MODEL',N'Соответствие марки и модели',    2, N'Автомобиль', 1, 40),
 (N'IN_COLOR',      N'Соответствие цвета',             2, N'Автомобиль', 1, 50),
 (N'IN_CONSTRUCTION', N'Проверка конструкции',         2, N'Автомобиль', 1, 60),
 (N'IN_TINT',       N'Проверка тонировки',             2, N'Автомобиль', 0, 70),
 (N'IN_TECH',       N'Общее техническое состояние',    2, N'Автомобиль', 1, 80),
 (N'IN_WANTED',     N'Проверка на розыск',             2, N'Юридические', 1, 90),
 (N'IN_RESTRICTIONS', N'Проверка ограничений',         2, N'Юридические', 1, 100),
 (N'IN_ARRESTS',    N'Проверка арестов',               2, N'Юридические', 1, 110),
 (N'IN_DISPOSAL',   N'Проверка статуса утилизации',    2, N'Юридические', 1, 120),
 (N'IN_HISTORY',    N'Проверка истории регистраций',   2, N'Юридические', 1, 130),
 (N'IN_ACCIDENTS',  N'Проверка истории ДТП',           2, N'Юридические', 0, 140);

INSERT INTO dbo.RejectionReasons (Code, Name) VALUES
 (N'DOC_MISSING',   N'Отсутствуют обязательные документы'),
 (N'DOC_INVALID',   N'Документы недействительны или просрочены'),
 (N'DATA_MISMATCH', N'Сведения в документах не совпадают с данными автомобиля'),
 (N'VIN_CHANGED',   N'Признаки изменения маркировок VIN'),
 (N'VIN_MISMATCH',  N'VIN не соответствует документам'),
 (N'CONSTRUCTION',  N'Недопустимые изменения конструкции'),
 (N'WANTED',        N'Транспортное средство находится в розыске'),
 (N'RESTRICTED',    N'На транспортное средство наложены ограничения'),
 (N'ARRESTS',       N'На транспортное средство наложен арест'),
 (N'DISPOSED',      N'Транспортное средство утилизировано'),
 (N'NON_PAYMENT',   N'Не уплачена государственная пошлина');

INSERT INTO dbo.PaymentTypes (Name, DefaultAmount) VALUES
 (N'Государственная пошлина за регистрацию', 60.00),
 (N'Пошлина за выдачу свидетельства о регистрации', 30.00),
 (N'Пошлина за выдачу регистрационных знаков', 45.00);

INSERT INTO dbo.PaymentStatuses (Code, Name) VALUES
 (N'PENDING', N'Ожидает оплаты'), (N'PAID', N'Оплачено'), (N'FAILED', N'Ошибка оплаты');

INSERT INTO dbo.RestrictionTypes (Name, Description) VALUES
 (N'Розыск', N'Транспортное средство объявлено в розыск'),
 (N'Ограничение', N'Ограничение регистрационных действий'),
 (N'Арест', N'Наложен арест судебным исполнителем'),
 (N'Утилизация', N'Транспортное средство утилизировано');

/* =====================================================================
   ДЕМОНСТРАЦИОННЫЕ ДАННЫЕ
   ===================================================================== */

INSERT INTO dbo.Owners (OwnerTypeID, OwnershipTypeID, FullName, BirthDate, INN, PassportSeries, PassportNumber, PassportIssuedBy, PassportIssuedDate, Address, Phone, Email, CreatedBy) VALUES
 (1,1,N'Ковалёв Андрей Сергеевич',   '1988-04-12', NULL, N'45 08', N'123456', N'Центральным РОВД г. Москвы', '2012-05-20', N'г. Москва, ул. Лесная, д. 14, кв. 25', N'+7 916 555-11-22', N'kovalev@example.ru', 2),
 (1,1,N'Смирнова Ольга Игоревна',    '1992-09-30', NULL, N'45 12', N'234567', N'Московским РОВД г. Москвы', '2014-08-11', N'г. Москва, ул. Арбат, д. 5, кв. 8', N'+7 916 555-33-44', N'smirnova@example.ru', 2),
 (1,1,N'Григорьев Дмитрий Павлович','1979-01-17', NULL, N'77 03', N'345678', N'Заводским РОВД г. Москвы', '2009-03-02', N'г. Москва, ул. Партизанская, д. 3', N'+7 916 555-55-66', NULL, 2),
 (2,1,N'ООО «АвтоТранс-Логистика»',  NULL, N'7708765432', NULL, NULL, NULL, NULL,         N'г. Москва, Ленинградский пр-т, д. 100, пом. 12', N'+7 495 333-22-11', N'info@autotrans.ru', 2),
 (1,2,N'Лебедев Игорь Владимирович','1985-06-25', NULL, N'77 15', N'456789', N'Октябрьским РОВД г. Москвы', '2015-11-30', N'г. Москва, ул. Пречистенка, д. 9', N'+7 916 555-77-88', NULL, 2);

INSERT INTO dbo.Vehicles (VIN, BodyNumber, ChassisNumber, BrandID, ModelID, ColorID, CategoryID, VehicleTypeID, ManufactureYear, EngineNumber, RegistrationNumber, Mileage, CurrentOwnerID, CreatedBy) VALUES
 (N'JT2BF22K1W0123456', N'BV-1001', NULL, 1, 1, 2, 2, 1, 2019, N'2AR-556677', N'А123ВС 77', 86500, 1, 2),
 (N'WVWZZZ3CZWE123456', N'BV-1002', NULL, 2, 4, 3, 2, 1, 2020, N'CZE-778899', N'В456ЕК 77', 54200, 2, 2),
 (N'KNADN512AF6123456', N'BV-1003', NULL, 3, 7, 1, 2, 1, 2021, N'G4FC-112233', N'Е789КХ 50', 31100, 3, 2),
 (N'XW8ZZZ61ZJG123456', N'BV-1004', NULL, 2, 6, 4, 2, 1, 2018, N'DFG-445566', N'К321МН 77', 120300, 4, 2),
 (N'Z94CB41AAGR123456', N'BV-1005', NULL, 4, 9, 6, 2, 1, 2017, N'G4FC-998877', N'М654ОР 77', 143700, 5, 2),
 (N'XTA219050M1234567', N'BV-1006', NULL, 5, 11, 5, 2, 1, 2020, N'21129-334455', N'Н987СТ 77', 40200, 1, 2);

-- Государственные номера: закреплены и за автомобилями, и отдельно за владельцами
INSERT INTO dbo.LicensePlates (PlateNumber, RegionCode, PlateTypeID, PlateStatusID, OwnerID, VehicleID, IssueDate, ExpiryDate, IssuedBy, Notes, CreatedBy) VALUES
 (N'А123ВС', N'77', 1, 2, 1, 1,    '2019-06-05', NULL,         N'МРЭО ГАИ, г. Москва', N'Основной знак автомобиля Toyota Camry', 2),
 (N'В456ЕК', N'77', 1, 2, 2, 2,    '2020-03-20', NULL,         N'МРЭО ГАИ, г. Москва', NULL, 2),
 (N'Е789КХ', N'50', 1, 1, 3, 3,    '2021-04-22', NULL,         N'МРЭО ГАИ, г. Москва', N'Передан владельцу', 2),
 (N'К321МН', N'77', 1, 2, 4, 4,    '2018-09-14', NULL,         N'МРЭО ГАИ, г. Москва', N'Корпоративный автомобиль', 2),
 (N'М654ОР', N'77', 1, 2, 5, 5,    '2017-11-02', NULL,         N'МРЭО ГАИ, г. Москва', NULL, 2),
 (N'Н987СТ', N'77', 1, 2, 5, 6,    '2020-07-18', NULL,         N'МРЭО ГАИ, г. Москва', N'Знак утерян владельцем', 2),
 (N'О001АА', N'77', 6, 2, 2, NULL, '2024-01-15', NULL,         N'МРЭО ГАИ, г. Москва', N'Персональный номер закреплён только за владельцем', 2),
 (N'Р002ВВ', N'77', 6, 1, 5, NULL, '2025-02-10', NULL,         N'МРЭО ГАИ, г. Москва', N'Резервный персональный номер', 2),
 (N'С003ЕЕ', N'77', 6, 2, 4, NULL, '2025-09-01', NULL,         N'МРЭО ГАИ, г. Москва', N'Закреплён за организацией', 2),
 (N'Т123УХ', N'77', 3, 3, 1, 6,    '2026-11-20', '2026-12-20', N'МРЭО ГАИ, г. Москва', N'Транзитный знак, срок действия истёк — изъят', 2);

INSERT INTO dbo.Applications (ApplicationNumber, OwnerID, VehicleID, OperatorID, InspectorID, StatusID, ActionTypeID, ApplicationDate, Comment, SubmittedAt, CreatedAt) VALUES
 (N'APP-20261201-0001', 1, 1, 2, 3, 3, 1, '2026-12-01', N'Первичная регистрация после покупки', '2026-12-01 10:20', '2026-12-01 09:05'),
 (N'APP-20261202-0001', 2, 2, 2, 3, 2, 3, '2026-12-02', N'Перерегистрация при смене владельца', '2026-12-02 11:40', '2026-12-02 10:15'),
 (N'APP-20261203-0001', 3, 3, 2, 3, 4, 1, '2026-12-03', N'Первичная регистрация', '2026-12-03 14:10', '2026-12-03 13:00'),
 (N'APP-20261204-0001', 4, 4, 2, NULL, 1, 2, '2026-12-04', N'Изменение данных организации', NULL, '2026-12-04 08:45'),
 (N'APP-20261205-0001', 5, 5, 2, NULL, 5, 1, '2026-12-05', NULL, NULL, '2026-12-05 16:20'),
 (N'APP-20261206-0001', 1, 6, 2, 3, 2, 1, '2026-12-06', N'Регистрация нового автомобиля', '2026-12-06 09:30', '2026-12-06 09:00');

-- История владения: у владельца может быть несколько автомобилей одновременно,
-- у автомобиля за время эксплуатации может быть несколько владельцев.
INSERT INTO dbo.VehicleOwnershipHistory (VehicleID, OwnerID, FromDate, ToDate, Reason) VALUES
 (1, 3, '2017-05-20', '2021-09-14', N'Договор купли-продажи № 17/2017'),
 (1, 2, '2021-09-14', '2024-11-05', N'Договор купли-продажи № 42/2021'),
 (1, 1, '2024-11-05', NULL,         N'Договор купли-продажи № 91/2024'),
 (2, 1, '2016-03-12', '2026-11-28', N'Договор купли-продажи № 05/2016'),
 (2, 2, '2026-11-28', NULL,         N'Договор купли-продажи № 77/2026'),
 (3, 5, '2019-08-01', '2026-11-20', N'Договор купли-продажи № 23/2019'),
 (3, 3, '2026-11-20', NULL,         N'Договор купли-продажи № 80/2026'),
 (4, 1, '2018-09-20', '2024-02-15', N'Договор купли-продажи № 31/2018'),
 (4, 4, '2024-02-15', NULL,         N'Договор купли-продажи № 12/2024'),
 (5, 2, '2017-11-10', '2026-11-25', N'Договор купли-продажи № 09/2017'),
 (5, 5, '2026-11-25', NULL,         N'Договор купли-продажи № 75/2026'),
 (6, 5, '2020-07-20', '2026-11-01', N'Договор купли-продажи № 18/2020'),
 (6, 1, '2026-11-01', NULL,         N'Договор купли-продажи № 68/2026');

INSERT INTO dbo.ApplicationHistory (ApplicationID, OldStatusID, NewStatusID, ChangedBy, ChangedAt, Comment) VALUES
 (1,NULL,1,2,'2026-12-01 09:10',N'Заявление принято'),
 (1,1,2,2,'2026-12-01 10:20',N'Передано инспектору'),
 (1,2,3,3,'2026-12-01 15:00',N'Регистрация одобрена'),
 (2,NULL,1,2,'2026-12-02 10:20',N'Заявление принято'),
 (2,1,2,2,'2026-12-02 11:40',N'Передано инспектору'),
 (3,NULL,1,2,'2026-12-03 13:10',N'Заявление принято'),
 (3,1,2,2,'2026-12-03 14:10',N'Передано инспектору'),
 (3,2,4,3,'2026-12-03 16:20',N'Отказано: VIN не соответствует документам'),
 (5,NULL,1,2,'2026-12-05 16:25',N'Заявление принято'),
 (5,1,5,2,'2026-12-09 11:00',N'Заявление отозвано владельцем'),
 (6,NULL,1,2,'2026-12-06 09:05',N'Заявление принято'),
 (6,1,2,2,'2026-12-06 09:30',N'Передано инспектору');

-- Документы по заявлениям (у документов автомобилей заполнен и владелец)
INSERT INTO dbo.Documents (DocumentTypeID, DocumentStatusID, OwnerID, VehicleID, DocumentNumber, Series, IssuedBy, IssuedDate, ExpiryDate, UploadedBy) VALUES
 (1,2,1,NULL,N'123456',N'45 08',N'Центральным РОВД г. Москвы','2012-05-20',NULL,2),
 (3,2,1,1,N'123456',N'77 АА',N'МРЭО ГАИ, г. Москва','2019-06-01',NULL,2),
 (4,2,1,1,N'ДКП-15/2026',NULL,N'ООО «АвтоТрейд»','2026-11-25',NULL,2),
 (7,2,1,1,N'0123456789',N'ХХХ',N'Страховая компания «Росгосстрах»','2026-01-10','2027-01-09',2),
 (8,2,1,1,N'123456789012345',NULL,N'Пункт техосмотра №7','2026-02-15','2027-02-14',2),
 (9,2,1,1,N'18801000000000000001',NULL,N'Банк','2026-11-28',NULL,2),
 (1,2,2,NULL,N'234567',N'45 12',N'Московским РОВД г. Москвы','2014-08-11',NULL,2),
 (3,2,2,2,N'234567',N'77 АВ',N'МРЭО ГАИ, г. Москва','2020-03-12',NULL,2),
 (4,2,2,2,N'ДКП-22/2026',NULL,N'ООО «АвтоМир»','2026-11-30',NULL,2),
 (7,2,2,2,N'0234567890',N'ХХХ',N'Страховая компания «Ингосстрах»','2026-04-01','2027-03-31',2),
 (8,2,2,2,N'234567890123456',NULL,N'Пункт техосмотра №3','2026-05-20','2027-05-19',2),
 (9,2,2,2,N'18801000000000000002',NULL,N'Банк','2026-12-01',NULL,2),
 (1,2,3,NULL,N'345678',N'77 03',N'Заводским РОВД г. Москвы','2009-03-02',NULL,2),
 (3,2,3,3,N'345678',N'50 АС',N'МРЭО ГАИ, г. Москва','2021-04-15',NULL,2),
 (4,2,3,3,N'ДКП-31/2026',NULL,N'ООО «АвтоТрейд»','2026-12-02',NULL,2),
 (7,1,3,3,N'0345678901',N'ХХХ',N'Страховая компания «Росгосстрах»','2026-06-01','2027-05-31',2),
 (2,2,4,NULL,N'77-Д-2026/001',NULL,N'ООО «АвтоТранс-Логистика»','2026-01-12',NULL,2),
 (3,2,4,4,N'456789',N'77 АЕ',N'МРЭО ГАИ, г. Москва','2022-02-10',NULL,2),
 (4,2,4,4,N'ДКП-44/2026',NULL,N'ООО «АвтоМир»','2026-11-27',NULL,2),
 (7,2,4,4,N'0456789012',N'ХХХ',N'Страховая компания «Ингосстрах»','2026-03-05','2027-03-04',2),
 (8,2,4,4,N'456789012345678',NULL,N'Пункт техосмотра №4','2026-06-10','2027-06-09',2),
 (9,2,4,4,N'18801000000000000003',NULL,N'Банк','2026-12-03',NULL,2),
 (1,2,5,NULL,N'456789',N'77 15',N'Октябрьским РОВД г. Москвы','2011-11-08',NULL,2),
 (3,2,5,5,N'567890',N'77 АК',N'МРЭО ГАИ, г. Москва','2023-05-22',NULL,2),
 (4,2,5,5,N'ДКП-55/2026',NULL,N'ООО «АвтоТрейд»','2026-12-01',NULL,2),
 (7,2,5,5,N'0567890123',N'ХХХ',N'Страховая компания «Росгосстрах»','2026-07-01','2027-06-30',2),
 (8,2,5,5,N'567890123456789',NULL,N'Пункт техосмотра №7','2026-08-15','2027-08-14',2),
 (9,2,5,5,N'18801000000000000004',NULL,N'Банк','2026-12-05',NULL,2);

INSERT INTO dbo.ApplicationDocuments (ApplicationID, DocumentID) VALUES
 (1,1),(1,2),(1,3),(1,4),(1,5),(1,6),
 (2,7),(2,8),(2,9),(2,10),(2,11),(2,12),
 (3,13),(3,14),(3,15),(3,16);

-- Результаты проверок по заявлениям 1, 2, 3
INSERT INTO dbo.CheckResults (ApplicationID, CheckTypeID, StageID, EmployeeID, ResultCode, Comment) VALUES
 (1,1,1,2,N'OK',NULL),(1,2,1,2,N'NA',NULL),(1,3,1,2,N'OK',NULL),(1,4,1,2,N'OK',NULL),(1,5,1,2,N'OK',NULL),(1,6,1,2,N'OK',NULL),(1,7,1,2,N'OK',NULL),(1,8,1,2,N'NA',NULL),
 (1,9,2,3,N'OK',NULL),(1,10,2,3,N'OK',NULL),(1,11,2,3,N'NA',NULL),(1,12,2,3,N'OK',NULL),(1,13,2,3,N'OK',NULL),(1,14,2,3,N'OK',NULL),(1,15,2,3,N'NA',NULL),(1,16,2,3,N'OK',NULL),
 (1,17,2,3,N'OK',NULL),(1,18,2,3,N'OK',NULL),(1,19,2,3,N'OK',NULL),(1,20,2,3,N'OK',NULL),(1,21,2,3,N'OK',NULL),(1,22,2,3,N'OK',NULL),
 (2,1,1,2,N'OK',NULL),(2,2,1,2,N'NA',NULL),(2,3,1,2,N'OK',NULL),(2,4,1,2,N'OK',NULL),(2,5,1,2,N'OK',NULL),(2,6,1,2,N'OK',NULL),(2,7,1,2,N'OK',NULL),(2,8,1,2,N'NA',NULL),
 (2,9,2,3,N'OK',NULL),(2,10,2,3,N'OK',NULL),(2,11,2,3,N'NA',NULL),(2,12,2,3,N'OK',NULL),(2,13,2,3,N'OK',NULL),(2,14,2,3,N'OK',NULL),(2,15,2,3,N'NA',NULL),(2,16,2,3,N'OK',NULL),
 (2,17,2,3,N'OK',NULL),(2,18,2,3,N'OK',NULL),(2,19,2,3,N'OK',NULL),(2,20,2,3,N'OK',NULL),(2,21,2,3,N'OK',NULL),(2,22,2,3,N'OK',NULL),
 (3,1,1,2,N'OK',NULL),(3,2,1,2,N'NA',NULL),(3,3,1,2,N'OK',NULL),(3,4,1,2,N'OK',NULL),(3,5,1,2,N'FAIL',N'Полис ОСАГО отсутствует'),(3,6,1,2,N'EXTRA',N'Диагностическая карта просрочена'),(3,7,1,2,N'OK',NULL),(3,8,1,2,N'NA',NULL),
 (3,9,2,3,N'FAIL',N'VIN не соответствует ПТС'),(3,10,2,3,N'OK',NULL),(3,11,2,3,N'NA',NULL),(3,12,2,3,N'OK',NULL),(3,13,2,3,N'OK',NULL),(3,14,2,3,N'OK',NULL),(3,15,2,3,N'NA',NULL),(3,16,2,3,N'OK',NULL),
 (3,17,2,3,N'OK',NULL),(3,18,2,3,N'OK',NULL),(3,19,2,3,N'OK',NULL),(3,20,2,3,N'OK',NULL),(3,21,2,3,N'OK',NULL),(3,22,2,3,N'OK',NULL);

-- Осмотры и решения
INSERT INTO dbo.VehicleInspections (ApplicationID, InspectorID, VinMatches, MarkingsReadable, MarkingsAltered, ConstructionChanged, ConstructionLegalized, ConstructionDocument, MatchesDocuments, Notes) VALUES
 (1,3,1,1,0,0,NULL,NULL,1,N'Автомобиль соответствует документам'),
 (2,3,1,1,0,0,NULL,NULL,1,N'Замечаний не выявлено'),
 (3,3,0,1,0,0,NULL,NULL,0,N'VIN на кузове не читается, следы вмешательства не обнаружены'),
 (6,3,NULL,NULL,NULL,NULL,NULL,NULL,NULL,N'Осмотр начат');

INSERT INTO dbo.ApplicationDecisions (ApplicationID, InspectorID, DecisionType, DecisionDate, DecisionComment) VALUES
 (1,3,N'APPROVE','2026-12-01 15:00',N'Регистрация одобрена'),
 (3,3,N'REJECT','2026-12-03 16:20',N'VIN не соответствует данным ПТС');

INSERT INTO dbo.DecisionReasons (DecisionID, ReasonID, Comment) VALUES
 (2,5,N'VIN на кузове не соответствует ПТС');

INSERT INTO dbo.Payments (ApplicationID, PaymentTypeID, PaymentStatusID, Amount, ReceiptNumber, PaidAt) VALUES
 (1,1,2,60.00,N'18801000000000000001','2026-11-28'),
 (1,3,2,45.00,N'18801000000000000005','2026-11-28'),
 (2,1,2,60.00,N'18801000000000000002','2026-12-01'),
 (3,1,2,60.00,N'18801000000000000006','2026-12-03'),
 (6,1,1,60.00,NULL,NULL);

INSERT INTO dbo.RestrictionResults (ApplicationID, RestrictionTypeID, IsFound, Comment, CheckedBy) VALUES
 (1,1,0,NULL,3),(1,2,0,NULL,3),(1,3,0,NULL,3),(1,4,0,NULL,3),
 (2,1,0,NULL,3),(2,2,0,NULL,3),(2,3,0,NULL,3),(2,4,0,NULL,3),
 (3,1,0,NULL,3),(3,2,0,NULL,3),(3,3,0,NULL,3),(3,4,0,NULL,3);

INSERT INTO dbo.AuditLog (UserID, UserLogin, Action, Entity, EntityID, Details, CreatedAt) VALUES
 (2,N'operator',N'LOGIN',N'Users','2',N'Вход в систему','2026-12-01 09:00'),
 (2,N'operator',N'APPLICATION_CREATED',N'Applications','1',N'Создано заявление APP-20261201-0001','2026-12-01 09:05'),
 (2,N'operator',N'APPLICATION_TRANSFERRED',N'Applications','1',N'Заявление передано инспектору','2026-12-01 10:20'),
 (3,N'inspector',N'LOGIN',N'Users','3',N'Вход в систему','2026-12-01 14:45'),
 (3,N'inspector',N'APPLICATION_APPROVED',N'Applications','1',N'Регистрация одобрена','2026-12-01 15:00'),
 (2,N'operator',N'APPLICATION_CREATED',N'Applications','3',N'Создано заявление APP-20261203-0001','2026-12-03 13:00'),
 (3,N'inspector',N'APPLICATION_REJECTED',N'Applications','3',N'Отказ: VIN не соответствует документам','2026-12-03 16:20');

/* =====================================================================
   ПРЕДСТАВЛЕНИЯ ДЛЯ УДОБСТВА (только чтение)
   ===================================================================== */

GO
CREATE VIEW dbo.vw_Applications AS
SELECT
    a.ApplicationID,
    a.ApplicationNumber,
    a.ApplicationDate,
    s.Name  AS StatusName,
    s.Code  AS StatusCode,
    o.FullName AS OwnerName,
    o.Phone    AS OwnerPhone,
    v.RegistrationNumber,
    v.VIN,
    b.Name AS BrandName,
    m.Name AS ModelName,
    act.Name AS ActionName,
    u.FullName AS OperatorName,
    i.FullName AS InspectorName,
    a.CreatedAt,
    a.SubmittedAt,
    a.DecidedAt
FROM dbo.Applications a
JOIN dbo.ApplicationStatuses s ON s.StatusID = a.StatusID
JOIN dbo.Owners o ON o.OwnerID = a.OwnerID
JOIN dbo.Vehicles v ON v.VehicleID = a.VehicleID
JOIN dbo.VehicleBrands b ON b.BrandID = v.BrandID
JOIN dbo.VehicleModels m ON m.ModelID = v.ModelID
JOIN dbo.RegistrationActionTypes act ON act.ActionTypeID = a.ActionTypeID
JOIN dbo.Users u ON u.UserID = a.OperatorID
LEFT JOIN dbo.Users i ON i.UserID = a.InspectorID;
GO

GO
CREATE VIEW dbo.vw_Vehicles AS
SELECT
    v.VehicleID,
    v.VIN,
    v.BodyNumber,
    v.ChassisNumber,
    v.RegistrationNumber,
    b.Name AS BrandName,
    m.Name AS ModelName,
    c.Name AS ColorName,
    cat.Code AS CategoryCode,
    t.Name AS TypeName,
    v.ManufactureYear,
    v.Mileage,
    o.FullName AS OwnerName,
    v.CurrentOwnerID,
    v.IsDisposed
FROM dbo.Vehicles v
JOIN dbo.VehicleBrands b ON b.BrandID = v.BrandID
JOIN dbo.VehicleModels m ON m.ModelID = v.ModelID
LEFT JOIN dbo.VehicleColors c ON c.ColorID = v.ColorID
LEFT JOIN dbo.VehicleCategories cat ON cat.CategoryID = v.CategoryID
LEFT JOIN dbo.VehicleTypes t ON t.VehicleTypeID = v.VehicleTypeID
LEFT JOIN dbo.Owners o ON o.OwnerID = v.CurrentOwnerID;
GO

PRINT N'База GAI_RegistrationDB успешно создана. Демо-данные загружены.';
GO
