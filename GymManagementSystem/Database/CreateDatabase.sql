/*
  Fitness Center / Gym Management System
  SQL Server 2016+ recommended. Execute this entire file in SSMS.
  The script creates a local database and a starter administrator account.
*/
IF DB_ID(N'GymManagementDB') IS NULL
BEGIN
    CREATE DATABASE GymManagementDB;
END;
GO

USE GymManagementDB;
GO

/* ID generators. These produce IDs such as MID00001 and EID00001. */
IF OBJECT_ID(N'dbo.MemberSeq', N'SO') IS NULL CREATE SEQUENCE dbo.MemberSeq AS INT START WITH 1 INCREMENT BY 1;
IF OBJECT_ID(N'dbo.EmployeeSeq', N'SO') IS NULL CREATE SEQUENCE dbo.EmployeeSeq AS INT START WITH 1 INCREMENT BY 1;
IF OBJECT_ID(N'dbo.EquipmentSeq', N'SO') IS NULL CREATE SEQUENCE dbo.EquipmentSeq AS INT START WITH 1 INCREMENT BY 1;
IF OBJECT_ID(N'dbo.ProgramSeq', N'SO') IS NULL CREATE SEQUENCE dbo.ProgramSeq AS INT START WITH 1 INCREMENT BY 1;
IF OBJECT_ID(N'dbo.PlanSeq', N'SO') IS NULL CREATE SEQUENCE dbo.PlanSeq AS INT START WITH 4 INCREMENT BY 1;
IF OBJECT_ID(N'dbo.EnrollmentSeq', N'SO') IS NULL CREATE SEQUENCE dbo.EnrollmentSeq AS INT START WITH 1 INCREMENT BY 1;
IF OBJECT_ID(N'dbo.FeeSeq', N'SO') IS NULL CREATE SEQUENCE dbo.FeeSeq AS INT START WITH 1 INCREMENT BY 1;
IF OBJECT_ID(N'dbo.SalarySeq', N'SO') IS NULL CREATE SEQUENCE dbo.SalarySeq AS INT START WITH 1 INCREMENT BY 1;
GO

IF OBJECT_ID(N'dbo.AppUsers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.AppUsers
    (
        UserID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AppUsers PRIMARY KEY,
        Username NVARCHAR(50) NOT NULL CONSTRAINT UQ_AppUsers_Username UNIQUE,
        PasswordHash VARBINARY(32) NOT NULL,
        PasswordSalt VARBINARY(16) NOT NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_AppUsers_IsActive DEFAULT (1),
        CreatedAt DATETIME2(0) NOT NULL CONSTRAINT DF_AppUsers_CreatedAt DEFAULT (SYSDATETIME())
    );
END;
GO

IF OBJECT_ID(N'dbo.Plans', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Plans
    (
        PlanID NVARCHAR(12) NOT NULL CONSTRAINT PK_Plans PRIMARY KEY,
        PlanName NVARCHAR(80) NOT NULL CONSTRAINT UQ_Plans_PlanName UNIQUE,
        PlanType NVARCHAR(30) NOT NULL,
        MemberCategory NVARCHAR(30) NOT NULL,
        DurationMonths INT NOT NULL,
        FeeAmount DECIMAL(12,2) NOT NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_Plans_IsActive DEFAULT (1),
        CONSTRAINT CK_Plans_Duration CHECK (DurationMonths > 0),
        CONSTRAINT CK_Plans_Fee CHECK (FeeAmount >= 0)
    );
END;
GO

IF OBJECT_ID(N'dbo.Members', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Members
    (
        MemberID NVARCHAR(12) NOT NULL CONSTRAINT PK_Members PRIMARY KEY,
        FirstName NVARCHAR(50) NOT NULL,
        LastName NVARCHAR(50) NOT NULL,
        DOB DATE NOT NULL,
        Gender NVARCHAR(12) NOT NULL,
        PhoneNo NVARCHAR(20) NOT NULL,
        Address NVARCHAR(250) NOT NULL,
        PostalCode NVARCHAR(15) NOT NULL,
        DOJ DATE NOT NULL,
        [plan] NVARCHAR(80) NOT NULL,
        CreatedAt DATETIME2(0) NOT NULL CONSTRAINT DF_Members_CreatedAt DEFAULT (SYSDATETIME()),
        CONSTRAINT FK_Members_Plans FOREIGN KEY ([plan]) REFERENCES dbo.Plans(PlanName)
    );
END;
GO

IF OBJECT_ID(N'dbo.Employees', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Employees
    (
        EmployeeID NVARCHAR(12) NOT NULL CONSTRAINT PK_Employees PRIMARY KEY,
        FirstName NVARCHAR(50) NOT NULL,
        LastName NVARCHAR(50) NOT NULL,
        Designation NVARCHAR(60) NOT NULL,
        DOB DATE NOT NULL,
        PhoneNo NVARCHAR(20) NOT NULL,
        Address NVARCHAR(250) NOT NULL,
        PostalCode NVARCHAR(15) NOT NULL,
        Salary DECIMAL(12,2) NOT NULL,
        JoiningDate DATE NOT NULL,
        Gender NVARCHAR(12) NOT NULL,
        EmploymentStatus NVARCHAR(20) NOT NULL CONSTRAINT DF_Employees_Status DEFAULT ('Active'),
        CONSTRAINT CK_Employees_Salary CHECK (Salary >= 0)
    );
END;
GO

IF OBJECT_ID(N'dbo.Equipment', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Equipment
    (
        EquipmentID NVARCHAR(12) NOT NULL CONSTRAINT PK_Equipment PRIMARY KEY,
        PlanID NVARCHAR(12) NULL,
        EquipmentName NVARCHAR(100) NOT NULL,
        SupplierContact NVARCHAR(50) NOT NULL,
        EquipmentType NVARCHAR(40) NOT NULL,
        DateOfPurchase DATE NOT NULL,
        Price DECIMAL(12,2) NOT NULL,
        Quantity INT NOT NULL,
        ConditionStatus NVARCHAR(30) NOT NULL CONSTRAINT DF_Equipment_Status DEFAULT ('Available'),
        TotalValue AS (Price * Quantity) PERSISTED,
        CONSTRAINT FK_Equipment_Plans FOREIGN KEY (PlanID) REFERENCES dbo.Plans(PlanID),
        CONSTRAINT CK_Equipment_Price CHECK (Price >= 0),
        CONSTRAINT CK_Equipment_Quantity CHECK (Quantity >= 0)
    );
END;
GO

IF OBJECT_ID(N'dbo.Programs', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Programs
    (
        ProgramID NVARCHAR(12) NOT NULL CONSTRAINT PK_Programs PRIMARY KEY,
        ProgramName NVARCHAR(100) NOT NULL,
        TrainerName NVARCHAR(100) NOT NULL,
        ProgramType NVARCHAR(50) NOT NULL,
        DateOfProgram DATE NOT NULL,
        Description NVARCHAR(500) NOT NULL CONSTRAINT DF_Programs_Description DEFAULT (N'')
    );
END;
GO

IF OBJECT_ID(N'dbo.ProgramEnrollments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ProgramEnrollments
    (
        EnrollmentID NVARCHAR(12) NOT NULL CONSTRAINT PK_ProgramEnrollments PRIMARY KEY,
        MemberID NVARCHAR(12) NOT NULL,
        ProgramID NVARCHAR(12) NOT NULL,
        EnrollmentDate DATE NOT NULL,
        EnrollmentStatus NVARCHAR(20) NOT NULL CONSTRAINT DF_Enrollments_Status DEFAULT ('Active'),
        CONSTRAINT FK_Enrollments_Members FOREIGN KEY (MemberID) REFERENCES dbo.Members(MemberID),
        CONSTRAINT FK_Enrollments_Programs FOREIGN KEY (ProgramID) REFERENCES dbo.Programs(ProgramID)
    );
END;
GO

IF OBJECT_ID(N'dbo.Fees', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Fees
    (
        FeeID NVARCHAR(12) NOT NULL CONSTRAINT PK_Fees PRIMARY KEY,
        MemberID NVARCHAR(12) NOT NULL,
        PaymentDate DATE NOT NULL,
        TotalFeeAmount DECIMAL(12,2) NOT NULL,
        PaidFeeAmount DECIMAL(12,2) NOT NULL,
        BalanceAmount AS (TotalFeeAmount - PaidFeeAmount) PERSISTED,
        PaymentMode NVARCHAR(30) NOT NULL,
        Notes NVARCHAR(500) NOT NULL CONSTRAINT DF_Fees_Notes DEFAULT (N''),
        CONSTRAINT FK_Fees_Members FOREIGN KEY (MemberID) REFERENCES dbo.Members(MemberID),
        CONSTRAINT CK_Fees_Amounts CHECK (TotalFeeAmount >= 0 AND PaidFeeAmount >= 0 AND PaidFeeAmount <= TotalFeeAmount)
    );
END;
GO

IF OBJECT_ID(N'dbo.Salaries', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Salaries
    (
        SalaryID NVARCHAR(12) NOT NULL CONSTRAINT PK_Salaries PRIMARY KEY,
        EmployeeID NVARCHAR(12) NOT NULL,
        PaymentDate DATE NOT NULL,
        BasicSalary DECIMAL(12,2) NOT NULL,
        AdditionalAmount DECIMAL(12,2) NOT NULL CONSTRAINT DF_Salaries_Additional DEFAULT (0),
        TotalAmount AS (BasicSalary + AdditionalAmount) PERSISTED,
        Notes NVARCHAR(500) NOT NULL CONSTRAINT DF_Salaries_Notes DEFAULT (N''),
        CONSTRAINT FK_Salaries_Employees FOREIGN KEY (EmployeeID) REFERENCES dbo.Employees(EmployeeID),
        CONSTRAINT CK_Salaries_Amounts CHECK (BasicSalary >= 0 AND AdditionalAmount >= 0)
    );
END;
GO

/* Starter membership plans. */
IF NOT EXISTS (SELECT 1 FROM dbo.Plans WHERE PlanID = N'PLN00001')
    INSERT INTO dbo.Plans (PlanID, PlanName, PlanType, MemberCategory, DurationMonths, FeeAmount, IsActive)
    VALUES (N'PLN00001', N'Monthly Fitness', N'Monthly', N'General', 1, 1500.00, 1);
IF NOT EXISTS (SELECT 1 FROM dbo.Plans WHERE PlanID = N'PLN00002')
    INSERT INTO dbo.Plans (PlanID, PlanName, PlanType, MemberCategory, DurationMonths, FeeAmount, IsActive)
    VALUES (N'PLN00002', N'Quarterly Fitness', N'Quarterly', N'General', 3, 4000.00, 1);
IF NOT EXISTS (SELECT 1 FROM dbo.Plans WHERE PlanID = N'PLN00003')
    INSERT INTO dbo.Plans (PlanID, PlanName, PlanType, MemberCategory, DurationMonths, FeeAmount, IsActive)
    VALUES (N'PLN00003', N'Annual Fitness', N'Annual', N'General', 12, 12000.00, 1);
GO

/*
  Initial login:
      Username: admin
      Password: Gym@12345
  PBKDF2-HMAC-SHA1, 120,000 iterations, 16-byte salt, 32-byte hash.
  Change this password from the application after first login.
*/
IF NOT EXISTS (SELECT 1 FROM dbo.AppUsers WHERE Username = N'admin')
BEGIN
    INSERT INTO dbo.AppUsers (Username, PasswordHash, PasswordSalt, IsActive)
    VALUES
    (
        N'admin',
        0x44C177185C5AD75E58334E7DE3B4EBA1270F6468CD3ABF0C19BF29A30D46BC9A,
        0xD25C8B61A1C84A77AD9E3A52060D4F12,
        1
    );
END;
GO

/* Useful indexes for the list and reporting screens. */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Members_PhoneNo' AND object_id = OBJECT_ID(N'dbo.Members'))
    CREATE INDEX IX_Members_PhoneNo ON dbo.Members(PhoneNo);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Fees_PaymentDate' AND object_id = OBJECT_ID(N'dbo.Fees'))
    CREATE INDEX IX_Fees_PaymentDate ON dbo.Fees(PaymentDate);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Salaries_PaymentDate' AND object_id = OBJECT_ID(N'dbo.Salaries'))
    CREATE INDEX IX_Salaries_PaymentDate ON dbo.Salaries(PaymentDate);
GO

PRINT 'GymManagementDB is ready.';
GO
