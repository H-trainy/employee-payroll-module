using Microsoft.AspNetCore.Mvc;
using PayrollModule.Services;

namespace PayrollModule.Controllers
{
    [ApiController, Route("api/employees")]
    public class EmployeesController : ControllerBase
    {
        private readonly IPayrollService _svc;
        public EmployeesController(IPayrollService svc) => _svc = svc;

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _svc.GetEmployeesAsync());
    }
}
