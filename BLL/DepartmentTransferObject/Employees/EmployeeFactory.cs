
using DAL.Entities;
using DAL.Entities.Comman.Enum;
using Microsoft.EntityFrameworkCore.Query;


namespace BLL.DepartmentTransferObject.Employees
{
    public  static class EmployeeFactory
    {
        public static  EmployeeToReturnDto ToResponse(this Employee Employee)
        {
            return new()
            {
                Id = Employee.Id,
                name = Employee.name,
                Salary = Employee.Salary,
                Age = Employee.Age,
                IsActive = Employee.IsActive,
                Email = Employee.Email,
                gender = Employee.gender.ToString(),
                EmployeeType = Employee.EmployeeType.ToString(),
                Image = Employee.ImageUrl,
                Department = Employee.Department != null ? Employee.Department.Name : "No Department"

            };
        }

        public static EmployeeDetailsResponse ToDetailsResponse(this Employee Employee)
        {
            return new()
            {
                Id = Employee.Id,
                name = Employee.name,
                Salary = Employee.Salary,
                Age = Employee.Age,
                IsActive = Employee.IsActive,
                Email = Employee.Email,
                gender = Employee.gender.ToString(),
                EmployeeType = Employee.EmployeeType.ToString(),
                HiringDate = Employee.HiringDate,
                Address = Employee.Address, 
                phoneNumber = Employee.phoneNumber, 
                CreateBy = Employee.CreateBy,
                CreateOn = Employee.CreateOn,
                LastModifiedBy = Employee.LastModifiedBy,
                LastModifiedOn = Employee.LastModifiedOn,
                Image = Employee.ImageUrl,
                Department = Employee.Department != null ? Employee.Department.Name : "No Department"

            };
        }

        public static Employee ToEntity(this EmployeeAddRequest request)
        {
            return new()
            {

                name = request.name,
                Salary = request.Salary,
                Age = request.Age,
                IsActive = request.IsActive,
                LastModifiedBy = 1,
                LastModifiedOn = DateTime.UtcNow,
                CreateBy = 1,
                Email = request.Email,
                phoneNumber = request.PhoneNumber,
                Address = request.Address,
                HiringDate = request.HiringDate,
                EmployeeType = Enum.TryParse<EmployeeType>(request.EmployeeType, out var emptype)? emptype: default ,
                gender =Enum.TryParse<Gender>(request.Gender, out var gen)? gen :default ,
                DeptId = request.DeptId



            };
        }

        public static Employee ToEntity(this EmployeeUpdateRequest request)
        {
            return new()
            {
                Id = request.Id,
                name = request.name,
                Salary = request.Salary,
                Age = request.Age,
                IsActive = request.IsActive,
                LastModifiedBy = 1,
                LastModifiedOn = DateTime.UtcNow,
                CreateBy = 1,
                Email = request.Email,
                phoneNumber = request.PhoneNumber,
                Address = request.Address,
                HiringDate = request.HiringDate,
                EmployeeType = Enum.TryParse<EmployeeType>(request.EmployeeType, out var emptype) ? emptype : default,
                gender = Enum.TryParse<Gender>(request.Gender, out var gen) ? gen : default,
                DeptId = request.DeptId
            };
        }
    }
}
