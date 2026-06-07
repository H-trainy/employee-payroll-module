using PayrollModule.Models;
using System.Data;
using Microsoft.Data.SqlClient;
using Dapper;

namespace PayrollModule.Repositories
{
    public class PayrollRepository : IPayrollRepository
    {
        private readonly string _conn;
        public PayrollRepository(IConfiguration config)
            => _conn = config.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<Employee>> GetEmployeesAsync()
        {
            using var db = new SqlConnection(_conn);
            return await db.QueryAsync<Employee>(
                "SELECT e.EmployeeId, e.Name, e.BasicSalary, d.Name AS Department " +
                "FROM Employees e JOIN Departments d ON d.DepartmentId = e.DepartmentId");
        }

        public async Task<IEnumerable<PayslipDto>> RunPayrollAsync(int month, int year)
        {
            using var db = new SqlConnection(_conn);
            return await db.QueryAsync<PayslipDto>(
                "usp_RunPayroll",
                new { Month = month, Year = year },
                commandType: CommandType.StoredProcedure);
        }

        public async Task<PagedResult<PayslipDto>?> GetPayrollAsync(int month, int year, int page, int pageSize)
        {
            using var db = new SqlConnection(_conn);
            
            // Get total count
            var countSql = @"SELECT COUNT(*) FROM PayrollDetails pd
                           JOIN PayrollRuns pr ON pr.RunId = pd.RunId
                           WHERE pr.Month = @Month AND pr.Year = @Year";
            
            var totalRecords = await db.ExecuteScalarAsync<int>(countSql, new { Month = month, Year = year });
            
            if (totalRecords == 0)
                return null;

            // Get paged data with Month and Year
            var dataSql = @"SELECT pd.*, e.Name, pr.Month, pr.Year
                          FROM PayrollDetails pd
                          JOIN Employees e ON e.EmployeeId = pd.EmployeeId
                          JOIN PayrollRuns pr ON pr.RunId = pd.RunId
                          WHERE pr.Month = @Month AND pr.Year = @Year
                          ORDER BY e.Name
                          OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";
            
            var offset = (page - 1) * pageSize;
            var data = await db.QueryAsync<PayslipDto>(dataSql, 
                new { Month = month, Year = year, Offset = offset, PageSize = pageSize });

            return new PagedResult<PayslipDto>
            {
                Data = data,
                TotalRecords = totalRecords,
                TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
            };
        }

        public async Task<PayslipDto?> GetSlipAsync(int runId, int employeeId)
        {
            using var db = new SqlConnection(_conn);
            return await db.QueryFirstOrDefaultAsync<PayslipDto>(
                @"SELECT pd.*, e.Name, pr.Month, pr.Year
                  FROM PayrollDetails pd
                  JOIN Employees e ON e.EmployeeId = pd.EmployeeId
                  JOIN PayrollRuns pr ON pr.RunId = pd.RunId
                  WHERE pd.RunId = @RunId AND pd.EmployeeId = @EmployeeId",
                new { RunId = runId, EmployeeId = employeeId });
        }
    }
}
