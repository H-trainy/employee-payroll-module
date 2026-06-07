using Microsoft.AspNetCore.Mvc;
using PayrollModule.Models;
using PayrollModule.Services;

namespace PayrollModule.Controllers
{
    [ApiController, Route("api/payroll")]
    public class PayrollController : ControllerBase
    {
        private readonly IPayrollService _svc;
        public PayrollController(IPayrollService svc) => _svc = svc;

        [HttpPost("run")]
        public async Task<IActionResult> Run([FromBody] PayrollRunRequest req)
        {
            var (isDuplicate, slips) = await _svc.RunPayrollAsync(req.Month, req.Year);
            if (isDuplicate)
                return Conflict(new { message = "Payroll already run for this month/year." });
            return StatusCode(201, slips);
        }

        [HttpGet("{month:int}/{year:int}")]
        public async Task<IActionResult> Get(int month, int year, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            if (page < 1) page = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 10;

            var result = await _svc.GetPayrollAsync(month, year, page, pageSize);
            if (result == null)
                return NotFound();

            return Ok(new
            {
                page,
                pageSize,
                totalRecords = result.TotalRecords,
                totalPages = result.TotalPages,
                data = result.Data
            });
        }

        [HttpGet("{runId:int}/slip/{employeeId:int}")]
        public async Task<IActionResult> GetSlip(int runId, int employeeId)
        {
            var slip = await _svc.GetSlipAsync(runId, employeeId);
            return slip is null ? NotFound() : Ok(slip);
        }

        [HttpGet("{runId:int}/slip/{employeeId:int}/print")]
        public async Task<IActionResult> PrintSlip(int runId, int employeeId)
        {
            var slip = await _svc.GetSlipAsync(runId, employeeId);
            if (slip is null)
                return NotFound();

            var html = GeneratePrintablePayslip(slip, runId);
            return Content(html, "text/html");
        }

        private string GeneratePrintablePayslip(PayslipDto slip, int runId)
        {
            var monthName = new DateTime(2000, slip.Month ?? 1, 1).ToString("MMMM");
            return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <title>Payslip - {slip.Name}</title>
    <style>
        @media print {{
            .no-print {{ display: none; }}
        }}
        body {{
            font-family: Arial, sans-serif;
            max-width: 800px;
            margin: 20px auto;
            padding: 20px;
        }}
        .header {{
            text-align: center;
            border-bottom: 2px solid #333;
            padding-bottom: 10px;
            margin-bottom: 20px;
        }}
        .company {{
            font-size: 24px;
            font-weight: bold;
            color: #333;
        }}
        .payslip-title {{
            font-size: 18px;
            color: #666;
            margin-top: 5px;
        }}
        .info-section {{
            margin: 20px 0;
        }}
        .info-row {{
            display: flex;
            justify-content: space-between;
            padding: 8px 0;
            border-bottom: 1px solid #eee;
        }}
        .info-label {{
            font-weight: bold;
            color: #555;
        }}
        .info-value {{
            color: #333;
        }}
        table {{
            width: 100%;
            border-collapse: collapse;
            margin: 20px 0;
        }}
        th, td {{
            padding: 12px;
            text-align: left;
            border-bottom: 1px solid #ddd;
        }}
        th {{
            background-color: #f5f5f5;
            font-weight: bold;
        }}
        .amount {{
            text-align: right;
        }}
        .total-row {{
            font-weight: bold;
            font-size: 16px;
            background-color: #f0f0f0;
        }}
        .footer {{
            margin-top: 40px;
            padding-top: 20px;
            border-top: 2px solid #333;
            text-align: center;
            color: #666;
            font-size: 12px;
        }}
        .print-button {{
            background-color: #4CAF50;
            color: white;
            padding: 10px 20px;
            border: none;
            border-radius: 4px;
            cursor: pointer;
            font-size: 16px;
            margin: 20px 0;
        }}
        .print-button:hover {{
            background-color: #45a049;
        }}
    </style>
</head>
<body>
    <button class='print-button no-print' onclick='window.print()'>🖨️ Print Payslip</button>
    
    <div class='header'>
        <div class='company'>HR Technology Company</div>
        <div class='payslip-title'>Payslip for {monthName} {slip.Year}</div>
    </div>

    <div class='info-section'>
        <div class='info-row'>
            <span class='info-label'>Employee Name:</span>
            <span class='info-value'>{slip.Name}</span>
        </div>
        <div class='info-row'>
            <span class='info-label'>Employee ID:</span>
            <span class='info-value'>{slip.EmployeeId}</span>
        </div>
        <div class='info-row'>
            <span class='info-label'>Payroll Run ID:</span>
            <span class='info-value'>{runId}</span>
        </div>
        <div class='info-row'>
            <span class='info-label'>Period:</span>
            <span class='info-value'>{monthName} {slip.Year}</span>
        </div>
    </div>

    <table>
        <thead>
            <tr>
                <th>Description</th>
                <th class='amount'>Amount (₹)</th>
            </tr>
        </thead>
        <tbody>
            <tr>
                <td>Basic Salary</td>
                <td class='amount'>{slip.BasicSalary:N2}</td>
            </tr>
            <tr>
                <td>Total Working Days</td>
                <td class='amount'>{slip.TotalWorkingDays}</td>
            </tr>
            <tr>
                <td>Days Present</td>
                <td class='amount'>{slip.DaysPresent}</td>
            </tr>
            <tr style='background-color: #f9f9f9;'>
                <td><strong>Gross Pay</strong></td>
                <td class='amount'><strong>{slip.GrossPay:N2}</strong></td>
            </tr>
        </tbody>
    </table>

    <table>
        <thead>
            <tr>
                <th>Deductions</th>
                <th class='amount'>Amount (₹)</th>
            </tr>
        </thead>
        <tbody>
            <tr>
                <td>Provident Fund (PF) - 12%</td>
                <td class='amount'>{slip.PFDeduction:N2}</td>
            </tr>
            <tr>
                <td>Professional Tax</td>
                <td class='amount'>{slip.ProfessionalTax:N2}</td>
            </tr>
            <tr class='total-row'>
                <td>Net Pay</td>
                <td class='amount'>₹ {slip.NetPay:N2}</td>
            </tr>
        </tbody>
    </table>

    <div class='footer'>
        <p>This is a computer-generated payslip and does not require a signature.</p>
        <p>Generated on {DateTime.Now:dd-MMM-yyyy HH:mm}</p>
    </div>
</body>
</html>";
        }
    }
}
