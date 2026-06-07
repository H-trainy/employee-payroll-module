using PayrollModule.Models;

namespace PayrollModule.Services
{
    public interface IPayrollService
    {
        Task<IEnumerable<Employee>> GetEmployeesAsync();
        Task<(bool isDuplicate, IEnumerable<PayslipDto>? slips)> RunPayrollAsync(int month, int year);
        Task<PagedResult<PayslipDto>?> GetPayrollAsync(int month, int year, int page, int pageSize);
        Task<PayslipDto?> GetSlipAsync(int runId, int employeeId);
    }
}
