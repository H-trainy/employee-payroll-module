namespace PayrollModule.Models
{
    public class PayslipDto
    {
        public int RunId { get; set; }
        public int EmployeeId { get; set; }
        public string Name { get; set; } = "";
        public decimal BasicSalary { get; set; }
        public int TotalWorkingDays { get; set; }
        public int DaysPresent { get; set; }
        public decimal GrossPay { get; set; }
        public decimal PFDeduction { get; set; }
        public decimal ProfessionalTax { get; set; }
        public decimal NetPay { get; set; }
        public int? Month { get; set; }
        public int? Year { get; set; }
    }
}
