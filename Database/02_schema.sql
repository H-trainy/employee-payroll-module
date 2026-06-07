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