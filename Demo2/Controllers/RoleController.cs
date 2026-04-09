using DAL.Entities.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using Presentation_Layer.View_Models.Roles;
using Presentation_Layer.View_Models.Users;
using System.Threading.Tasks;

namespace Presentation_Layer.Controllers
{
    //[Authorize(Roles ="Admin")]
    public class RoleController(RoleManager<IdentityRole> rolemanager, IWebHostEnvironment environment , UserManager<ApplicationUser> userManager) : Controller
    {
        private readonly RoleManager<IdentityRole> _rolemanager = rolemanager;
        private readonly IWebHostEnvironment _env = environment;
        private readonly UserManager<ApplicationUser> _userManager = userManager;

        [HttpGet]
        public async Task<IActionResult> Index(string SearchValue)
        {
            var rolesQuery = _rolemanager.Roles.AsQueryable();

            if (!string.IsNullOrEmpty(SearchValue))
                rolesQuery = rolesQuery.Where(e => e.Name.ToLower().Contains(SearchValue.ToLower()));

            var rolesList = await rolesQuery.Select(r =>
               new RoleVm
               {
                   Id = r.Id,
                   Name = r.Name,
               }
            ).ToListAsync();

            return View(rolesList);
        }


        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RoleVm role)
        {
            if (ModelState.IsValid)
            {
                await _rolemanager.CreateAsync(new IdentityRole()
                {
                    Name = role.Name,
                });
                return RedirectToAction(nameof(Index));
            }

            return View(role);
        }


        [HttpGet]
        public async Task<IActionResult> DetailsAsync(string? id)
        {
            if (id is null)
                return BadRequest();

            var Role = await _rolemanager.FindByIdAsync(id);
            if (Role == null)
                return NotFound();

            var rolevm = new RoleVm()
            {
                Id = Role.Id,
                Name = Role.Name,
       
            };

            return View(rolevm);
        }


        [HttpGet]
        public async Task<IActionResult> EditAsync(string? id)
        {
            if (id is null)
                return BadRequest();
            var Role = await _rolemanager.FindByIdAsync(id);
            if (Role is null)
                return NotFound();
            var users = await _userManager.Users.ToListAsync();
            return View(new RoleVm()
            {
                Id = Role.Id,
                Name = Role.Name,
                Users = users.Select(user => new RoleUserVm()
                {
                    UserId = user.Id,
                    UserName = user.UserName,
                    IsSelected = _userManager.IsInRoleAsync(user, Role.Name).Result
                }).ToList()

            });
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditAsync(string id, RoleVm rolevm)
        {
            if (!ModelState.IsValid)
                return View(rolevm);
            var message = string.Empty;
            try
            {
                var role = await _rolemanager.FindByIdAsync(id);
                if (role is null)
                    return NotFound();
                role.Name = rolevm.Name;
             

                var Result = await _rolemanager.UpdateAsync(role);
                

                foreach (var roleuser in rolevm.Users)
                {
                    
                    var user = await _userManager.FindByIdAsync(roleuser.UserId);
                    if(user is not null)
                    {
                        if(roleuser.IsSelected && !await _userManager.IsInRoleAsync(user,role.Name))
                            await _userManager.AddToRoleAsync(user,role.Name);
                        else if (!roleuser.IsSelected&& await _userManager.IsInRoleAsync(user,role.Name))
                            await _userManager.RemoveFromRoleAsync(user,role.Name);

                    }
                }

                if (Result.Succeeded)
                    return RedirectToAction(nameof(Index));
                else
                    message = "Role Can't Be Updated ";
            }
            catch (Exception ex)
            {

                message = _env.IsDevelopment() ? ex.Message : "Role Can't Be Updated";

            }
            return View(rolevm);

        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAsync(string id)
        {
            var role = await _rolemanager.FindByIdAsync(id);
            var message = string.Empty;

            try
            {
                if (role is not null)
                {
                    await _rolemanager.DeleteAsync(role);
                    return RedirectToAction(nameof(Index));
                }
                message = "There Error While Deleting The Role";
            }
            catch (Exception ex)
            {
                message = _env.IsDevelopment() ? ex.Message : "Role Can't Be Updated";

            }

            return RedirectToAction(nameof(Index));
        }

    }
}
