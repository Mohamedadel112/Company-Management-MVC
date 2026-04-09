using AutoMapper;
using BLL.DepartmentTransferObject.Departments;
using DAL.Data;
using Demo2.Models;
using Demo2.Services.Department;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Presentation_Layer.View_Models;

namespace Demo2.Controllers
{
    [Authorize]
    public class DepartmentController( IDepartmentServices1 departmentServices, IMapper Mapper, ILogger<DepartmentController> logger, IWebHostEnvironment environment) : Controller
    {
        private readonly IDepartmentServices1 _ds = departmentServices;
        private readonly ILogger _loger = logger;
        private readonly IMapper _mapper = Mapper;
        private readonly IWebHostEnvironment _environment = environment;

         
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Handle Null Context
        
            ViewData["Message"] = "Hello In My Project";

            // تنفيذ الاستعلام النهائي
            var departments = await _ds.GetAllAsync();//SearchValue);

            return View(departments);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DepartmentViewModel dept)
        {
            if (!ModelState.IsValid)
                return View(dept);

            var message = string.Empty;
            try
            {
                var DepartmentCreated = _mapper.Map<DepartmentViewModel,DepartmentRequest>(dept);
                var result =await _ds.AddAsync(DepartmentCreated);
                if (result > 0)
                {
                    TempData["Message"] = "The Department IS Created Successfully √ ";

                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData["Error"] = "The Department IS Not Created   ";
                    ModelState.AddModelError(string.Empty, message);
                    return View(dept);
                }

            }
            catch (Exception ex)
            {

                _loger.LogError(ex, ex.Message);
                if (_environment.IsDevelopment())
                {
                    message = ex.Message;
                    return View(dept);
                }
                else
                {
                    message = "Department Can't be Created";
                    return View("Error", message);
                }

            }

        }



        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id is null)
                return BadRequest();

            var department =await _ds.GetByIdAsync(id.Value);
            if (department == null)
                return NotFound();
            return View(department);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null)
                return BadRequest();
            var department =await _ds.GetByIdAsync(id.Value);
            if (department == null)
                return NotFound();

            var DepartmentVm = _mapper.Map<DepartmentDetailsResponse, DepartmentViewModel>(department);

            return View(DepartmentVm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,DepartmentViewModel dept)
        {
            if (!ModelState.IsValid)
                return View(dept);
            var message = string.Empty;
            try
            {
                var DepartmentUpdated = _mapper.Map<DepartmentUpdateRequest>(dept);
                DepartmentUpdated.ID = id; 
                var result =await _ds.UpdateAsync(DepartmentUpdated);
                if (result > 0)
                {
                    TempData["Message"] = "The Department IS Updated Successfully √ ";
                    return RedirectToAction(nameof(Index)); 
                }
                else
                {
                    TempData["Error"] = "The Department IS Not Updated   ";
                    ModelState.AddModelError(string.Empty, message);
                    return View(dept);
                }
            }
            catch (Exception ex)
            {
                _loger.LogError(ex, ex.Message);
                if (_environment.IsDevelopment())
                {
                    message = ex.Message;
                    return View(dept);
                }
                else
                {
                    message = "Department Can't be Updated";
                    return View("Error", message);
                }
            }




        }

        //[HttpGet]
        //public IActionResult Delete(int? id)
        //{
        //    if (id is null)
        //        return BadRequest();
        //    var department = _ds.GetById(id.Value);
        //    if (department == null)
        //        return NotFound();
        //    return View(department);
        //}

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var result =await _ds.DeleteAsync(id);
            var message = string.Empty;
            try
            {
                if (result)
                {
                    TempData["Message"] = "The Department IS Deleted Successfully √ ";
                    return RedirectToAction(nameof(Index));
                }
                message = "Department Can't Be Deleted";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "The Department IS Not Deleted   ";
                _loger.LogError(ex, ex.Message);
            message = _environment.IsDevelopment() ? ex.Message : "The Department IS Not Deleted ";
            }
            ModelState.AddModelError(string.Empty, message);
            return View(nameof(Index));
        }



    }
}
