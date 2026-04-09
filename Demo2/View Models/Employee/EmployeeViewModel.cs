namespace Presentation_Layer.View_Models.Employee
{
    public class EmployeeViewModel
    {
        public string name { get; set; }
        public string? PhoneNumber { get; set; }
        public int Age { get; set; }
        public bool IsActive { get; set; }
        public string? Address { get; set; }
        public string Email { get; set; }
        public decimal Salary { get; set; }
        public DateOnly HiringDate { get; set; }
        public string Gender { get; set; }
        public string EmployeeType { get; set; }
        public int? DeptId { get; set; }
        public IFormFile? Image { get; set; }

    }
}
