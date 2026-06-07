IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'PayrollDB')
BEGIN
    CREATE DATABASE PayrollDB;
END
GO

USE PayrollDB;
GO

IF OBJECT_ID('PayrollDetails', 'U') IS NOT NULL DROP TABLE PayrollDetails;
IF OBJECT_ID('PayrollRuns', 'U') IS NOT NULL DROP TABLE PayrollRuns;
IF OBJECT_ID('Attendance', 'U') IS NOT NULL DROP TABLE Attendance;
IF OBJECT_ID('Employees', 'U') IS NOT NULL DROP TABLE Employees;
IF OBJECT_ID('Departments', 'U') IS NOT NULL DROP TABLE Departments;
GO

CREATE TABLE Departments (
    DepartmentId INT IDENTITY PRIMARY KEY,
    Name         NVARCHAR(100) NOT NULL
);

CREATE TABLE Employees (
    EmployeeId   INT IDENTITY PRIMARY KEY,
    Name         NVARCHAR(150) NOT NULL,
    BasicSalary  DECIMAL(12,2) NOT NULL,
    DepartmentId INT NOT NULL REFERENCES Departments(DepartmentId)
);

CREATE TABLE Attendance (
    AttendanceId   INT IDENTITY PRIMARY KEY,
    EmployeeId     INT NOT NULL REFERENCES Employees(EmployeeId),
    Month          INT NOT NULL CHECK (Month BETWEEN 1 AND 12),
    Year           INT NOT NULL,
    DaysPresent    INT NOT NULL,
    TotalWorkingDays INT NOT NULL,
    UNIQUE (EmployeeId, Month, Year)
);

CREATE TABLE PayrollRuns (
    RunId          INT IDENTITY PRIMARY KEY,
    Month          INT NOT NULL,
    Year           INT NOT NULL,
    RunDate        DATETIME NOT NULL DEFAULT GETDATE(),
    IsFinalized    BIT NOT NULL DEFAULT 1,
    UNIQUE (Month, Year)
);

CREATE TABLE PayrollDetails (
    DetailId       INT IDENTITY PRIMARY KEY,
    RunId          INT NOT NULL REFERENCES PayrollRuns(RunId),
    EmployeeId     INT NOT NULL REFERENCES Employees(EmployeeId),
    BasicSalary    DECIMAL(12,2) NOT NULL,
    TotalWorkingDays INT NOT NULL,
    DaysPresent    INT NOT NULL,
    GrossPay       DECIMAL(12,2) NOT NULL,
    PFDeduction    DECIMAL(12,2) NOT NULL,
    ProfessionalTax DECIMAL(12,2) NOT NULL,
    NetPay         DECIMAL(12,2) NOT NULL
);

CREATE INDEX IX_PayrollDetails_RunId ON PayrollDetails(RunId);
CREATE INDEX IX_Attendance_EmpMonthYear ON Attendance(EmployeeId, Month, Year);
GO

INSERT INTO Departments (Name) VALUES ('Engineering'), ('HR');

INSERT INTO Employees (Name, BasicSalary, DepartmentId) VALUES
('Ravi Sharma',   30000, 1),
('Priya Nair',    28000, 1),
('Amit Kulkarni', 35000, 1),
('Sunita Reddy',  25000, 2),
('Karan Mehta',   22000, 2);

DECLARE @M INT = MONTH(GETDATE()), @Y INT = YEAR(GETDATE());
INSERT INTO Attendance (EmployeeId, Month, Year, DaysPresent, TotalWorkingDays) VALUES
(1, @M, @Y, 24, 26),
(2, @M, @Y, 26, 26),
(3, @M, @Y, 20, 26),
(4, @M, @Y, 25, 26),
(5, @M, @Y,  0, 26);
GO

CREATE OR ALTER PROCEDURE usp_RunPayroll
    @Month INT,
    @Year  INT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM PayrollRuns WHERE Month = @Month AND Year = @Year)
    BEGIN
        RAISERROR('DUPLICATE_RUN', 16, 1);
        RETURN;
    END

    INSERT INTO PayrollRuns (Month, Year) VALUES (@Month, @Year);
    DECLARE @RunId INT = SCOPE_IDENTITY();

    INSERT INTO PayrollDetails
        (RunId, EmployeeId, BasicSalary, TotalWorkingDays, DaysPresent,
         GrossPay, PFDeduction, ProfessionalTax, NetPay)
    SELECT
        @RunId,
        e.EmployeeId,
        e.BasicSalary,
        a.TotalWorkingDays,
        a.DaysPresent,
        CASE WHEN a.TotalWorkingDays = 0 THEN 0
             ELSE ROUND((e.BasicSalary / a.TotalWorkingDays) * a.DaysPresent, 2)
        END AS GrossPay,
        ROUND(e.BasicSalary * 0.12, 2)  AS PFDeduction,
        200                              AS ProfessionalTax,
        CASE WHEN a.TotalWorkingDays = 0 THEN 0
             ELSE ROUND((e.BasicSalary / a.TotalWorkingDays) * a.DaysPresent, 2)
                  - ROUND(e.BasicSalary * 0.12, 2) - 200
        END AS NetPay
    FROM Employees e
    INNER JOIN Attendance a
        ON a.EmployeeId = e.EmployeeId
       AND a.Month = @Month
       AND a.Year  = @Year;

    SELECT pd.*, e.Name
    FROM PayrollDetails pd
    INNER JOIN Employees e ON e.EmployeeId = pd.EmployeeId
    WHERE pd.RunId = @RunId;
END;
GO

PRINT 'Database setup completed successfully!';

