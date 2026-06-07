using PayrollModule.Models;
using PayrollModule.Repositories;

namespace PayrollModule.Services
{
    public class PayrollService : IPayrollService
    {
        private readonly IPayrollRepository _repo;

        public PayrollService(IPayrollRepository repo) => _repo = repo;

        public async Task<IEnumerable<Employee>> GetEmployeesAsync()
            => await _repo.GetEmployeesAsync();

        public async Task<(bool isDuplicate, IEnumerable<PayslipDto>? slips)> RunPayrollAsync(int month, int year)
        {
            var existing = await _repo.GetPayrollAsync(month, year, 1, 1);
            if (existing != null && existing.TotalRecords > 0)
                return (true, null);

            var slips = await _repo.RunPayrollAsync(month, year);
            return (false, slips);
        }

        public async Task<PagedResult<PayslipDto>?> GetPayrollAsync(int month, int year, int page, int pageSize)
            => await _repo.GetPayrollAsync(month, year, page, pageSize);

        public async Task<PayslipDto?> GetSlipAsync(int runId, int employeeId)
            => await _repo.GetSlipAsync(runId, employeeId);
    }
}
