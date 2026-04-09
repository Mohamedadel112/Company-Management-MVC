using Azure.Core.Pipeline;
using DAL.Entities.Comman.Enum;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DepartmentTransferObject.Employees
{
    public class EmployeeToReturnDto
    {
        public int Id { get; set; }
        public string name { get; set; } = null;
        public int? Age { get; set; }
        [Display(Name = "Is Active")]
        public bool IsActive { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
        public string gender { get; set; }
        [Display(Name = "Employee Type")]
        public string EmployeeType { get; set; }
        [DataType(DataType.Currency)]
        public decimal Salary { get; set; }
        public string? Department { get; set; }
        public string? Image { get; set; }

    }
}
