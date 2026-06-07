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
    UNIQUE (Month, Year)          -- prevents duplicate runs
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