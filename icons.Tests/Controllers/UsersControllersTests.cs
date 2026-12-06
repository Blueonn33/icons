using icons.Controllers;
using icons.Core.Contracts;
using icons.Core.ViewModels.Users;
using icons.Data.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;
using System.Security.Claims;

namespace icons.Tests.Controllers
{
    [TestFixture]
    public class UsersControllerTests
    {
        private Mock<IUserService> _mockUserService;
        private Mock<UserManager<ApplicationUser>> _mockUserManager;
        private UsersController _controller;

        [SetUp]
        public void SetUp()
        {
            _mockUserService = new Mock<IUserService>();

            var userStoreMock = new Mock<IUserStore<ApplicationUser>>();
            _mockUserManager = new Mock<UserManager<ApplicationUser>>(
                userStoreMock.Object, null!, null!, null!, null!, null!, null!, null!, null!);

            _controller = new UsersController(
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

        // NoContentToShow
        [Test]
        public void NoContentToShow_WhenCalled_ReturnsDefaultView()
        {
            var result = _controller.NoContentToShow() as ViewResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ViewName, Is.Null);
        }

        // UserProfile
        [Test]
        public async Task UserProfile_WhenCurrentUserExists_SetsCurrentUserIdInViewBagAndReturnsViewWithModel()
        {
            var profileUser = new UserProfileViewModel();
            var currentUser = new ApplicationUser { Id = "current-user-1" };

            _mockUserService.Setup(s => s.GetUserProfileAsync("target-user-2"))
                .ReturnsAsync(profileUser);
            _mockUserManager.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
                .ReturnsAsync(currentUser);

            var result = await _controller.UserProfile("target-user-2") as ViewResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ViewName, Is.Null);
            Assert.That(result.Model, Is.EqualTo(profileUser));
            Assert.That(_controller.ViewBag.CurrentUserId, Is.EqualTo("current-user-1"));

            _mockUserService.Verify(s => s.GetUserProfileAsync("target-user-2"), Times.Once);
        }

        [Test]
        public async Task UserProfile_WhenCurrentUserIsNull_SetsCurrentUserIdToNullAndReturnsViewWithModel()
        {
            var profileUser = new UserProfileViewModel();

            _mockUserService.Setup(s => s.GetUserProfileAsync("target-user-2"))
                .ReturnsAsync(profileUser);
            _mockUserManager.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
                .ReturnsAsync((ApplicationUser?)null);

            var result = await _controller.UserProfile("target-user-2") as ViewResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Model, Is.EqualTo(profileUser));
            Assert.That(_controller.ViewBag.CurrentUserId, Is.Null);
        }
    }
}