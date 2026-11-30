using icons.Core.Contracts;
using icons.Core.ViewModels.Users;
using icons.Data.Constants;
using icons.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace icons.Controllers
{
    [Authorize(Roles = Roles.Admin)]
    public class UsersController(
        IUserService _userService,
        UserManager<ApplicationUser> _userManager) : Controller
    {
        [AllowAnonymous]
        [HttpGet]
        public IActionResult NoContentToShow()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> UserProfile(string id)
        {
            var user = await _userService.GetUserProfileAsync(id);
            var currentUser = await _userManager.GetUserAsync(User);

            ViewBag.CurrentUserId = currentUser?.Id;

            return View(user);
        }
    }
}
