using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DepartmentTransferObject.Employees
{
    public class EmployeeAddRequest
    {
        [Required]
        [MaxLength(30,ErrorMessage ="Max Length Is 30")]
        [MinLength(10,ErrorMessage ="Min Length Is 10")]
        public string name { get; set; }
        [Phone]
        [Display(Name ="Phone Number")]
        public string? PhoneNumber { get; set; }
        [Range(20,35)]
        public int Age { get; set; }

        [Display(Name ="Is Active")]
        public bool IsActive { get; set; }

        [RegularExpression(@"^\d{1,3}-[a-zA-Z]{5,10}-[a-zA-Z]{4,10}-[a-zA-Z]{5,10}$",
            ErrorMessage = "Address Must Be Like 123-Street-City-Country")]
        public string? Address { get; set; }

        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        [DataType(DataType.Currency)]
        public decimal Salary { get; set; }

        [Display(Name="Hiring Date")]
        public DateOnly HiringDate { get; set; }
        public string Gender { get; set; }
        public string EmployeeType { get; set; }

        [Display(Name ="Department")]
        public int? DeptId { get; set; }
        public IFormFile? Image { get; set; }


    }
}
