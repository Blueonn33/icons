using icons.Controllers;
using icons.Core.Contracts;
using icons.Core.DTO.Sources.Request;
using icons.Core.ViewModels.Icons;
using icons.Core.ViewModels.Sources;
using icons.Data.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Logging;
using Moq;
using System.Security.Claims;

namespace icons.Tests.Controllers
{
    [TestFixture]
    public class SourcesControllerTests
    {
        private Mock<ISourceService> _mockSourceService;
        private Mock<IIconService> _mockIconService;
        private Mock<UserManager<ApplicationUser>> _mockUserManager;
        private Mock<ILogger<SourcesController>> _mockLogger;
        private SourcesController _controller;

        [SetUp]
        public void SetUp()
        {
            _mockSourceService = new Mock<ISourceService>();
            _mockIconService = new Mock<IIconService>();
            _mockLogger = new Mock<ILogger<SourcesController>>();

            var userStoreMock = new Mock<IUserStore<ApplicationUser>>();
            _mockUserManager = new Mock<UserManager<ApplicationUser>>(
                userStoreMock.Object, null!, null!, null!, null!, null!, null!, null!, null!);

            _controller = new SourcesController(
                _mockSourceService.Object,
                _mockIconService.Object,
                _mockUserManager.Object,
                _mockLogger.Object);

            var httpContext = new DefaultHttpContext();
            _controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
            _controller.TempData = new TempDataDictionary(httpContext, Mock.Of<ITempDataProvider>());
        }

        [TearDown]
        public void TearDown()
        {
            _controller?.Dispose();
        }

        // CreateSource
        [Test]
        [TestCase(0)]
        [TestCase(-1)]
        public async Task CreateSource_WhenIconIdIsInvalid_ReturnsBadRequest(int invalidIconId)
        {
            var model = new SourceInputModel
            {
                IconId = invalidIconId,
                Name = "Wiki",
                SourceUrl = "https://wiki.test"
            };

            var result = await _controller.CreateSource(model);

            Assert.That(result, Is.InstanceOf<BadRequestResult>());
        }

        [Test]
        public async Task CreateSource_WhenModelStateIsInvalid_SetsErrorTempDataAndRedirectsToIcon()
        {
            _controller.ModelState.AddModelError("Name", "Required");
            var model = new SourceInputModel
            {
                IconId = 3,
                Name = "",
                SourceUrl = "https://wiki.test"
            };

            var result = await _controller.CreateSource(model) as RedirectToActionResult;

            Assert.That(_controller.TempData["Error"], Is.EqualTo("Попълни правилно всички полета."));
            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ActionName, Is.EqualTo("Icon"));
            Assert.That(result.ControllerName, Is.EqualTo("Icons"));
            Assert.That(result.RouteValues!["id"], Is.EqualTo(3));
            _mockSourceService.Verify(s => s.AddSourceAsync(It.IsAny<AddSourceRequestData>()), Times.Never);
        }

        [Test]
        public async Task CreateSource_WhenIconDoesNotExist_ReturnsNotFound()
        {
            var model = new SourceInputModel
            {
                IconId = 99,
                Name = "Wiki",
                SourceUrl = "https://wiki.test"
            };

            _mockIconService.Setup(s => s.GetIconByIdAsync(99)).ReturnsAsync((IconDetailsViewModel?)null);

            var result = await _controller.CreateSource(model);

            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task CreateSource_WhenCurrentUserIsNull_ReturnsNotFound()
        {
            var model = new SourceInputModel
            {
                IconId = 1,
                Name = "Wiki",
                SourceUrl = "https://wiki.test"
            };

            _mockIconService.Setup(s => s.GetIconByIdAsync(1))
                .ReturnsAsync(new IconDetailsViewModel { Id = 1, UserId = "owner-1" });
            _mockUserManager.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
                .ReturnsAsync((ApplicationUser?)null);
            _mockUserManager.Setup(u => u.FindByIdAsync("owner-1"))
                .ReturnsAsync(new ApplicationUser { Id = "owner-1" });

            var result = await _controller.CreateSource(model);

            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task CreateSource_WhenIconUserIsNull_ReturnsNotFound()
        {
            var model = new SourceInputModel
            {
                IconId = 1,
                Name = "Wiki",
                SourceUrl = "https://wiki.test"
            };

            _mockIconService.Setup(s => s.GetIconByIdAsync(1))
                .ReturnsAsync(new IconDetailsViewModel { Id = 1, UserId = "missing-owner" });
            _mockUserManager.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
                .ReturnsAsync(new ApplicationUser { Id = "user-1" });
            _mockUserManager.Setup(u => u.FindByIdAsync("missing-owner"))
                .ReturnsAsync((ApplicationUser?)null);

            var result = await _controller.CreateSource(model);

            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task CreateSource_WhenCurrentUserIsNotOwner_ReturnsForbid()
        {
            var model = new SourceInputModel
            {
                IconId = 1,
                Name = "Wiki",
                SourceUrl = "https://wiki.test"
            };

            _mockIconService.Setup(s => s.GetIconByIdAsync(1))
                .ReturnsAsync(new IconDetailsViewModel { Id = 1, UserId = "owner-1" });
            _mockUserManager.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
                .ReturnsAsync(new ApplicationUser { Id = "other-user" });
            _mockUserManager.Setup(u => u.FindByIdAsync("owner-1"))
                .ReturnsAsync(new ApplicationUser { Id = "owner-1" });

            var result = await _controller.CreateSource(model);

            Assert.That(result, Is.InstanceOf<ForbidResult>());
        }

        [Test]
        public async Task CreateSource_WhenValidAndUserIsOwner_AddsSourceSetsSuccessTempDataAndRedirects()
        {
            var owner = new ApplicationUser { Id = "owner-1" };
            var model = new SourceInputModel
            {
                IconId = 1,
                Name = "Fandom Wiki",
                SourceUrl = "https://fandom.example/icon-1"
            };

            _mockIconService.Setup(s => s.GetIconByIdAsync(1))
                .ReturnsAsync(new IconDetailsViewModel { Id = 1, UserId = "owner-1" });
            _mockUserManager.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>())).ReturnsAsync(owner);
            _mockUserManager.Setup(u => u.FindByIdAsync("owner-1")).ReturnsAsync(owner);

            var result = await _controller.CreateSource(model) as RedirectToActionResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ActionName, Is.EqualTo("Icon"));
            Assert.That(result.ControllerName, Is.EqualTo("Icons"));
            Assert.That(result.RouteValues!["id"], Is.EqualTo(1));
            Assert.That(_controller.TempData["Success"], Is.EqualTo("Успешно качи източник"));

            _mockSourceService.Verify(s => s.AddSourceAsync(It.Is<AddSourceRequestData>(src =>
                src.Name == "Fandom Wiki" &&
                src.SourceUrl == "https://fandom.example/icon-1" &&
                src.IconId == 1 &&
                src.UserId == "owner-1")), Times.Once);
        }

        [Test]
        public async Task CreateSource_WhenServiceThrowsException_SetsErrorTempDataAndRedirects()
        {
            var owner = new ApplicationUser { Id = "owner-1" };
            var model = new SourceInputModel
            {
                IconId = 1,
                Name = "Fandom Wiki",
                SourceUrl = "https://fandom.example/icon-1"
            };

            _mockIconService.Setup(s => s.GetIconByIdAsync(1))
                .ReturnsAsync(new IconDetailsViewModel { Id = 1, UserId = "owner-1" });
            _mockUserManager.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>())).ReturnsAsync(owner);
            _mockUserManager.Setup(u => u.FindByIdAsync("owner-1")).ReturnsAsync(owner);
            _mockSourceService.Setup(s => s.AddSourceAsync(It.IsAny<AddSourceRequestData>()))
                .ThrowsAsync(new Exception("Insert failed"));

            var result = await _controller.CreateSource(model) as RedirectToActionResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ActionName, Is.EqualTo("Icon"));
            Assert.That(result.ControllerName, Is.EqualTo("Icons"));
            Assert.That(result.RouteValues!["id"], Is.EqualTo(1));
            Assert.That(_controller.TempData["Error"], Is.EqualTo("Възникна грешка при качването на източник"));
        }
    }
}