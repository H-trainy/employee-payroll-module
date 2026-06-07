using PayrollModule.Models;

namespace PayrollModule.Repositories
{
    public interface IPayrollRepository
    {
        Task<IEnumerable<Employee>> GetEmployeesAsync();
        Task<IEnumerable<PayslipDto>> RunPayrollAsync(int month, int year);
        Task<PagedResult<PayslipDto>?> GetPayrollAsync(int month, int year, int page, int pageSize);
        Task<PayslipDto?> GetSlipAsync(int runId, int employeeId);
    }
}
