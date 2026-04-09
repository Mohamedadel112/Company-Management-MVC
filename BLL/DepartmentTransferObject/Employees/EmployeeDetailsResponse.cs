using DAL.Entities.Comman.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DepartmentTransferObject.Employees
{
    public class EmployeeDetailsResponse
    {
        public int Id { get; set; }
        public DateOnly CreateOn { get; set; }
        public int CreateBy { get; set; }
        public int LastModifiedBy { get; set; }
        public DateTime LastModifiedOn { get; set; }
        public string name { get; set; } = null;
        public int? Age { get; set; }
        public bool IsActive { get; set; }
        public string? phoneNumber { get; set; }
        public string? Email { get; set; }
        public DateOnly HiringDate { get; set; }
        public string gender { get; set; }
        public string EmployeeType { get; set; }
        public string? Address { get; set; }
        public decimal Salary { get; set; }

        public string? Department { get; set; }

        public string? Image { get; set; }
    }
}
