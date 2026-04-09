using BLL.DepartmentTransferObject.Employees;
using DAL.Entities.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Presentation_Layer.View_Models.Users;
using System.Threading.Tasks;

namespace Presentation_Layer.Controllers
{
    //[Authorize(Roles = "Admin")]
    public class UserController(UserManager<ApplicationUser> userManager , IWebHostEnvironment environment) : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly IWebHostEnvironment _env = environment;


        [HttpGet]
        public async Task<IActionResult> Index(string SearchValue)
        {
            var usersQuery = _userManager.Users.AsQueryable();

            if (!string.IsNullOrEmpty(SearchValue))
                 usersQuery = usersQuery.Where(e => e.Email. ToLower().Contains(SearchValue.ToLower()));
            
                var usersList = await usersQuery.Select(u =>
                
                   new UserVM
                   {
                       Id = u.Id,
                       Fname = u.Fname,
                       Lname = u.Lname,
                       Email = u.Email
                   }
                   
                ).ToListAsync();

                foreach ( var user in usersList )
                {
                    user.Roles = await _userManager.GetRolesAsync(await _userManager.FindByIdAsync(user.Id));
                }
                return View(usersList);
            
        }



        [HttpGet]
        public async Task<IActionResult> DetailsAsync(string? id)
        {
            if (id is null)
                return BadRequest();

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();

            var uservm = new UserVM()
            {
                Id = user.Id,
                Fname = user.Fname,
                Lname = user.Lname,
                Email = user.Email,
                Roles = _userManager.GetRolesAsync(user).Result
            };

            return View(uservm);
        }


        [HttpGet]
        public async Task<IActionResult> EditAsync(string? id)
        {
            if (id is null)
                return BadRequest();
            var user = await _userManager.FindByIdAsync(id);
            if (user is null)
                return NotFound();
            return View(new UserVM()
            {
                Id = user.Id,
                Fname = user.Fname,
                Lname = user.Lname,
                Email = user.Email,
                Roles = _userManager.GetRolesAsync(user).Result
            });
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditAsync(string id, UserVM uservm)
        {
            if (!ModelState.IsValid)
                return View(uservm);
            var message = string.Empty;
            try
            {
                var user = await _userManager.FindByIdAsync(id);
                if (user is null)
                    return NotFound();
                user.Fname = uservm.Fname;
                user.Lname = uservm.Lname;
                user.Email = uservm.Email;

                var Result = await _userManager.UpdateAsync(user);
                if (Result.Succeeded)
                    return RedirectToAction(nameof(Index));
                else
                    message = "User Can't Be Updated ";
            }
            catch (Exception ex)
            {
               
                    message = _env.IsDevelopment() ?ex.Message: "User Can't Be Updated";
               
            }
            return View(uservm);

        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            var message = string.Empty;

            try
            {
                if(user is not null)
                {
                   await _userManager.DeleteAsync(user);
                    return RedirectToAction(nameof(Index));
                }
                message = "There Error While Deleting The User";
            }
            catch (Exception ex)
            {
                message = _env.IsDevelopment() ? ex.Message : "User Can't Be Updated";

            }

            return RedirectToAction(nameof(Index));
        }

































    }
}
