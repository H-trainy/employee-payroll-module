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