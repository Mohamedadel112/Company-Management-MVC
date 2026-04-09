using AutoMapper;
using BLL.DepartmentTransferObject.Employees;
using BLL.Services.Employees;
using DAL.Entities;
using Demo2.Services.Department;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation_Layer.View_Models.Employee;

namespace Demo2.Controllers
{
    [Authorize]
    public class EmployeeController(IEmployeeServices EmployeeServices, ILogger<EmployeeController> logger,/*IDepartmentServices1 deptService*/ IWebHostEnvironment environment) : Controller
    {
        private readonly IEmployeeServices _es = EmployeeServices;
        private readonly ILogger _loger = logger;
        private readonly IWebHostEnvironment _environment = environment;
        //private readonly IDepartmentServices1 _deptService = deptService; This First Way For Injection Dependensy


        [HttpGet]
        public async Task<IActionResult> Index(string SearchValue)
        { 
            var Employees =await _es.GetAllAsync(SearchValue);
            return View(Employees);
        }

        [HttpGet]
        public IActionResult CreateAsync(/*IDepartmentServices1 deptService*/) // علي مستوي الميثود 
        {
            //ViewData["Departments"]= _deptService.GetAll(); This Second For Injection Dependensy  
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAsync(EmployeeUpdateRequest EmpVM) // Replace EmployeeUpdateDto
        {
            if (!ModelState.IsValid)
                return View(EmpVM);

            var message = string.Empty;
            try
            {
                var result =await _es.AddAsync(new EmployeeAddRequest() 
                { 
                    name=EmpVM.name,
                    PhoneNumber=EmpVM.PhoneNumber,
                    Address=EmpVM.Address,
                    Age=EmpVM.Age,
                    Gender=EmpVM.Gender,
                    Email=EmpVM.Email,  
                    EmployeeType=EmpVM.EmployeeType,
                    IsActive=EmpVM.IsActive,
                    HiringDate=EmpVM.HiringDate,
                    Salary=EmpVM.Salary,
                    Image=EmpVM.Image,
                    DeptId=EmpVM.DeptId,
                   
                
                });

                if (result > 0)
                {
                    TempData["Message"] = "The Employee IS Created Successfully √ ";

                }

                else
                {
                   TempData["Error"] = "The Employee IS Not Created  "; 
                    ModelState.AddModelError(string.Empty, message);
                    return View(EmpVM);
                }

                    return RedirectToAction(nameof(Index));

            }
            catch (Exception ex)
            {

                _loger.LogError(ex, ex.Message);
                if (_environment.IsDevelopment())
                {
                    message = ex.Message;
                    return View(EmpVM);
                }
                else
                {
                    message = "Employee Can't be Created";
                    return View("Error", message);
                }

            }
        }

        [HttpGet]
        public async Task<IActionResult> DetailsAsync(int? id)
        {
            if (id is null)
                return BadRequest();

            var Employee =await _es.GetByIdAsync(id.Value);
            if (Employee == null)
                return NotFound();
            return View(Employee);
        }
      
        
        [HttpGet]
        public async Task<IActionResult> EditAsync(int? id, EmployeeUpdateRequest EmpVM)
        {
            if (id is null)
                return BadRequest();
            var Employee =await _es.GetByIdAsync(id.Value);
            if (Employee is null)
                return NotFound();
            return View(new EmployeeUpdateRequest() // Replace EmployeeUpdateDto
            {
                EmployeeType = Employee.EmployeeType,
                Gender = Employee.gender,
                Address = Employee.Address,
                Email = Employee.Email,
                HiringDate = Employee.HiringDate,
                IsActive = Employee.IsActive,
                name = Employee.name,
                Salary = Employee.Salary,
                PhoneNumber = Employee.phoneNumber,
                Age = (int) Employee.Age!

            });
        }


        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> EditAsync(int id, EmployeeUpdateRequest emp)
        {
            if (!ModelState.IsValid)
                return View(emp);
            var message = string.Empty;
            try
            {
                var result = await _es.UpdateAsync(emp);

                if (result > 0)
                {
                    TempData["Message"] = "The Employee IS Updated Successfully √ ";
                }           
                else
                {
                    TempData["Error"] = "The Employee IS Not Updated ";
                    ModelState.AddModelError(string.Empty, message);
                    return View(emp);
                }
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _loger.LogError(ex, ex.Message);
                if (_environment.IsDevelopment())
                {
                    message = ex.Message;
                    return View(emp);
                }
                else
                {
                    message = "Employee Can't be Updated";
                    return View("Error", message);
                }
            }

        }


        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> DeleteAsync(int id)
        {
            try
            {
                var employee =await _es.GetByIdAsync(id);
                if (employee == null)
                {
                    TempData["ErrorMessage"] = "Employee not found.";
                    return RedirectToAction(nameof(Index));
                }

                var result =await _es.DeleteAsync(id);
                if (result)
                {
                    TempData["Message"] = "Employee deleted successfully √ ";
                }
                else
                {
                    TempData["Error"] = "Employee can't be deleted.";
                }
            }
            catch (Exception ex)
            {
                _loger.LogError(ex, ex.Message);
                TempData["ErrorMessage"] = _environment.IsDevelopment()
                    ? ex.Message
                    : "An error occurred while deleting the employee.";
            }

            return RedirectToAction(nameof(Index));
        }

        //[HttpGet]
        //public IActionResult Delete(int? id)
        //{
        //    if (id is null)
        //        return BadRequest();
        //    var Employee = _es.GetById(id.Value);
        //    if (Employee == null)
        //        return NotFound();
        //    return View(Employee);
        //}

    }
}
