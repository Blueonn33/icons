using icons.Areas.Admin.Controllers;
using icons.Core.Contracts;
using icons.Core.ViewModels.Users;
using icons.Data.Constants;
using icons.Data.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;

namespace icons.Tests.Controllers
{
    [TestFixture]
    public class AdminHomeControllerTests
    {
        private Mock<IUserService> _mockUserService;
        private Mock<UserManager<ApplicationUser>> _mockUserManager;
        private HomeController _controller;

        [SetUp]
        public void SetUp()
        {
            _mockUserService = new Mock<IUserService>();

            var userStoreMock = new Mock<IUserStore<ApplicationUser>>();
            _mockUserManager = new Mock<UserManager<ApplicationUser>>(
                userStoreMock.Object, null!, null!, null!, null!, null!, null!, null!, null!);

            _controller = new HomeController(
                _mockUserService.Object,
                _mockUserManager.Object);

            var httpContext = new DefaultHttpContext();
            _controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
            _controller.TempData = new TempDataDictionary(httpContext, Mock.Of<ITempDataProvider>());
        }

        [TearDown]
        public void TearDown()
        {
            _controller?.Dispose();
        }

        // Index
        [Test]
        public async Task Index_WhenNoNonAdminUsersExist_ReturnsNoUsersView()
        {
            var users = new List<UserViewModel>
            {
                new UserViewModel { Roles = new List<string> { Roles.Admin } }
            };

            _mockUserService.Setup(s => s.GetAllUsersAsync()).ReturnsAsync(users);

            var result = await _controller.Index() as ViewResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ViewName, Is.EqualTo("NoUsers"));
            Assert.That(result.Model, Is.Null);
        }

        [Test]
        public async Task Index_WhenNonAdminUsersExist_ReturnsDefaultViewWithModel()
        {
            var users = new List<UserViewModel>
            {
                new UserViewModel { Roles = new List<string> { Roles.Admin } },
                new UserViewModel { Roles = new List<string>() }
            };

            _mockUserService.Setup(s => s.GetAllUsersAsync()).ReturnsAsync(users);

            var result = await _controller.Index() as ViewResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ViewName, Is.Null);
            var model = result.Model as UsersAllViewModel;
            Assert.That(model, Is.Not.Null);
            Assert.That(model!.Users, Is.EqualTo(users));
        }

        // DeleteUser
        [Test]
        public async Task DeleteUser_WhenCalled_DeletesUserAndRedirectsToIndex()
        {
            var result = await _controller.DeleteUser("user-1") as RedirectToActionResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ActionName, Is.EqualTo("Index"));
            _mockUserService.Verify(s => s.DeleteUserAsync("user-1"), Times.Once);
        }

        // PromoteUser
        [Test]
        public async Task PromoteUser_WhenServiceReturnsFalse_ReturnsBadRequest()
        {
            _mockUserService.Setup(s => s.PromoteUserAsync("user-1")).ReturnsAsync(false);

            var result = await _controller.PromoteUser("user-1") as BadRequestObjectResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Value, Is.EqualTo("Promotion failed."));
        }

        [Test]
        public async Task PromoteUser_WhenServiceReturnsTrue_RedirectsToIndex()
        {
            _mockUserService.Setup(s => s.PromoteUserAsync("user-1")).ReturnsAsync(true);

            var result = await _controller.PromoteUser("user-1") as RedirectToActionResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ActionName, Is.EqualTo("Index"));
        }

        // DemoteUser
        [Test]
        public async Task DemoteUser_WhenServiceReturnsFalse_ReturnsBadRequest()
        {
            _mockUserService.Setup(s => s.DemoteUserAsync("user-1")).ReturnsAsync(false);

            var result = await _controller.DemoteUser("user-1") as BadRequestObjectResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Value, Is.EqualTo("Demotion failed."));
        }

        [Test]
        public async Task DemoteUser_WhenServiceReturnsTrue_RedirectsToIndex()
        {
            _mockUserService.Setup(s => s.DemoteUserAsync("user-1")).ReturnsAsync(true);

            var result = await _controller.DemoteUser("user-1") as RedirectToActionResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ActionName, Is.EqualTo("Index"));
        }
    }
}