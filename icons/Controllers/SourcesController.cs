using icons.Core.Contracts;
using icons.Core.DTO.Sources.Request;
using icons.Core.ViewModels.Sources;
using icons.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace icons.Controllers
{
    public class SourcesController(
        ISourceService _sourceService,
        IIconService _iconService,
        UserManager<ApplicationUser> _userManager,
        ILogger<SourcesController> _logger) : BaseController
    {
        [HttpPost]
        public async Task<IActionResult> CreateSource(SourceInputModel model)
        {
            if (model.IconId <= 0)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Попълни правилно всички полета.";

                return RedirectToAction(nameof(Icon), "Icons", new
                {
                    id = model.IconId
                });
            }

            var icon = await _iconService.GetIconByIdAsync(model.IconId);

            if (icon == null)
            {
                return NotFound();
            }

            var currentUser = await _userManager.GetUserAsync(User);
            var iconUser = await _userManager.FindByIdAsync(icon.UserId);

            if (iconUser == null || currentUser == null)
            {
                return NotFound();
            }

            if (currentUser.Id != iconUser.Id)
            {
                return Forbid();
            }

            try
            {
                var source = new AddSourceRequestData()
                {
                    Name = model.Name,
                    SourceUrl = model.SourceUrl,
                    IconId = model.IconId,
                    UserId = iconUser.Id
                };

                await _sourceService.AddSourceAsync(source);
                TempData["Success"] = "Успешно качи източник";
            }
            catch (Exception e)
            {
                _logger.LogCritical("Възникна грешка. Провери logs");
                TempData["Error"] = "Възникна грешка при качването на източник";
            }

            return RedirectToAction(nameof(Icon), "Icons", new
            {
                id = model.IconId
            });
        }
    }
}
