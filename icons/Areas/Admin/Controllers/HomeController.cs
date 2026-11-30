using icons.Core.Contracts;
using icons.Core.ViewModels.Users;
using icons.Data.Constants;
using icons.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace icons.Areas.Admin.Controllers
{
    public class HomeController(
        IUserService _userService,
        UserManager<ApplicationUser> _userManager) : BaseAdminController
    {
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var users = await _userService.GetAllUsersAsync();
            var nonAdmins = users.Where(u => !u.Roles.Contains(Roles.Admin));

            var model = new UsersAllViewModel()
            {
                Users = users
            };

            if (!nonAdmins.Any())
            {
                return View("NoUsers");
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUser(string id)
        {
            await _userService.DeleteUserAsync(id);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> PromoteUser(string id)
        {
            var result = await _userService.PromoteUserAsync(id);

            if (!result)
            {
                return BadRequest("Promotion failed.");
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> DemoteUser(string id)
        {
            var result = await _userService.DemoteUserAsync(id);

            if (!result)
            {
                return BadRequest("Demotion failed.");
            }

            return RedirectToAction("Index");
        }
    }
}
