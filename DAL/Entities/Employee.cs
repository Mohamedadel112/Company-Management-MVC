using DAL.Entities.Comman.Enum;
using Demo2.Models;
using Microsoft.Identity.Client;

namespace DAL.Entities
{
    public class Employee:Base
    {
        public string name { get; set; } = null;
        public int? Age { get; set; }=null;
        public bool IsActive { get; set; }
        public string?  phoneNumber { get; set; }
        public string?  Email { get; set; }
        public DateOnly HiringDate { get; set; }
        public Gender gender { get; set; }
        public EmployeeType EmployeeType { get; set; }
        public string? Address { get; set; }
        public decimal Salary { get; set; }

       public virtual Department? Department { get; set; }

        public int? DeptId { get; set; }

        public string? ImageUrl { get; set; }
    }
}
