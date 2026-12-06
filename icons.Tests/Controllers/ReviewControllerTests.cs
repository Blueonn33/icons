using AutoMapper;
using icons.Controllers;
using icons.Core.Contracts;
using icons.Core.ViewModels.Icons;
using icons.Core.ViewModels.Reviews;
using icons.Data.Enums;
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
    public class ReviewsControllerTests
    {
        private Mock<IReviewService> _mockReviewService;
        private Mock<IIconService> _mockIconService;
        private Mock<UserManager<ApplicationUser>> _mockUserManager;
        private Mock<IMapper> _mockMapper;
        private Mock<ILogger<ReviewsController>> _mockLogger;
        private ReviewsController _controller;

        [SetUp]
        public void SetUp()
        {
            _mockReviewService = new Mock<IReviewService>();
            _mockIconService = new Mock<IIconService>();
            _mockMapper = new Mock<IMapper>();
            _mockLogger = new Mock<ILogger<ReviewsController>>();

            var userStoreMock = new Mock<IUserStore<ApplicationUser>>();
            _mockUserManager = new Mock<UserManager<ApplicationUser>>(
                userStoreMock.Object, null!, null!, null!, null!, null!, null!, null!, null!);

            _controller = new ReviewsController(
                _mockReviewService.Object,
                _mockIconService.Object,
                _mockUserManager.Object,
                _mockMapper.Object,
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

        // CreateReview
        [Test]
        public async Task CreateReview_WhenRatingIsNull_AddsModelErrorSetsTempDataErrorAndRedirects()
        {
            var model = new ReviewInputModel
            {
                IconId = 5,
                Title = "Great",
                Description = "Desc",
                Rating = null
            };

            var result = await _controller.CreateReview(5, model) as RedirectToActionResult;

            Assert.That(_controller.ModelState.ContainsKey(nameof(ReviewInputModel.Rating)), Is.True);
            Assert.That(_controller.TempData["Error"], Is.EqualTo("Попълни правилно всички полета."));
            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ActionName, Is.EqualTo("Icon"));
            Assert.That(result.ControllerName, Is.EqualTo("Icons"));
            Assert.That(result.RouteValues!["id"], Is.EqualTo(5));
        }

        [Test]
        public async Task CreateReview_WhenModelStateIsInvalid_SetsTempDataErrorAndRedirects()
        {
            _controller.ModelState.AddModelError("Title", "Required");
            var model = new ReviewInputModel
            {
                IconId = 3,
                Title = "",
                Rating = EnumReviewRating.Excellent
            };

            var result = await _controller.CreateReview(3, model) as RedirectToActionResult;

            Assert.That(_controller.TempData["Error"], Is.EqualTo("Попълни правилно всички полета."));
            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ActionName, Is.EqualTo("Icon"));
            Assert.That(result.ControllerName, Is.EqualTo("Icons"));
            Assert.That(result.RouteValues!["id"], Is.EqualTo(3));
        }

        [Test]
        public async Task CreateReview_WhenIconDoesNotExist_ReturnsNotFound()
        {
            var model = new ReviewInputModel { IconId = 99, Title = "Title", Rating = EnumReviewRating.VeryGood };
            _mockIconService.Setup(s => s.GetIconByIdAsync(99)).ReturnsAsync((IconDetailsViewModel?)null);
            _mockUserManager.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
                .ReturnsAsync(new ApplicationUser { Id = "user-1" });

            var result = await _controller.CreateReview(99, model);

            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task CreateReview_WhenUserIsNull_ReturnsNotFound()
        {
            var model = new ReviewInputModel { IconId = 1, Title = "Title", Rating = EnumReviewRating.VeryGood };
            _mockIconService.Setup(s => s.GetIconByIdAsync(1)).ReturnsAsync(new IconDetailsViewModel { Id = 1 });
            _mockUserManager.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
                .ReturnsAsync((ApplicationUser?)null);

            var result = await _controller.CreateReview(1, model);

            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task CreateReview_WhenValid_AddsReviewSetsSuccessTempDataAndRedirects()
        {
            var user = new ApplicationUser
            {
                Id = "user-1",
                Name = "Nozel",
                ProfilePictureUrl = "https://img.url/avatar.png"
            };
            var model = new ReviewInputModel
            {
                IconId = 1,
                Title = "Amazing",
                Description = "Top character",
                Rating = EnumReviewRating.Excellent
            };

            _mockIconService.Setup(s => s.GetIconByIdAsync(1)).ReturnsAsync(new IconDetailsViewModel { Id = 1 });
            _mockUserManager.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>())).ReturnsAsync(user);

            var result = await _controller.CreateReview(1, model) as RedirectToActionResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ActionName, Is.EqualTo("Icon"));
            Assert.That(result.ControllerName, Is.EqualTo("Icons"));
            Assert.That(result.RouteValues!["id"], Is.EqualTo(1));
            Assert.That(_controller.TempData["Success"], Is.EqualTo("Успешно написа ревю"));

            _mockReviewService.Verify(s => s.AddReviewAsync(It.Is<ReviewInputModel>(r =>
                r.Title == "Amazing" &&
                r.Description == "Top character" &&
                r.IconId == 1 &&
                r.Rating == EnumReviewRating.Excellent &&
                r.UserId == "user-1" &&
                r.Username == "Nozel" &&
                r.UserProfilePictureUrl == "https://img.url/avatar.png")), Times.Once);
        }

        [Test]
        public async Task CreateReview_WhenServiceThrowsException_SetsErrorTempDataAndRedirects()
        {
            var user = new ApplicationUser { Id = "user-1", Name = "Nozel", ProfilePictureUrl = "pic.png" };
            var model = new ReviewInputModel { IconId = 1, Title = "Title", Rating = EnumReviewRating.Excellent };

            _mockIconService.Setup(s => s.GetIconByIdAsync(1)).ReturnsAsync(new IconDetailsViewModel { Id = 1 });
            _mockUserManager.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>())).ReturnsAsync(user);
            _mockReviewService.Setup(s => s.AddReviewAsync(It.IsAny<ReviewInputModel>()))
                .ThrowsAsync(new Exception("DB error"));

            var result = await _controller.CreateReview(1, model) as RedirectToActionResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ActionName, Is.EqualTo("Icon"));
            Assert.That(result.ControllerName, Is.EqualTo("Icons"));
            Assert.That(result.RouteValues!["id"], Is.EqualTo(1));
            Assert.That(_controller.TempData["Error"], Is.EqualTo("Не е въведена оценка"));
        }

        // DeleteReview
        [Test]
        public async Task DeleteReview_WhenReviewDoesNotExist_ReturnsNotFound()
        {
            _mockReviewService.Setup(s => s.GetReviewByIdAsync(10)).ReturnsAsync((ReviewViewModel?)null);

            var result = await _controller.DeleteReview(10);

            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task DeleteReview_WhenDeleteReturnsFalse_ReturnsNotFound()
        {
            _mockReviewService.Setup(s => s.GetReviewByIdAsync(1))
                .ReturnsAsync(new ReviewViewModel { Id = 1, IconId = 7 });
            _mockReviewService.Setup(s => s.DeleteReviewAsync(1)).ReturnsAsync(false);

            var result = await _controller.DeleteReview(1);

            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task DeleteReview_WhenDeleteReturnsTrue_SetsSuccessTempDataAndRedirects()
        {
            _mockReviewService.Setup(s => s.GetReviewByIdAsync(1))
                .ReturnsAsync(new ReviewViewModel { Id = 1, IconId = 7 });
            _mockReviewService.Setup(s => s.DeleteReviewAsync(1)).ReturnsAsync(true);

            var result = await _controller.DeleteReview(1) as RedirectToActionResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ActionName, Is.EqualTo("Icon"));
            Assert.That(result.ControllerName, Is.EqualTo("Icons"));
            Assert.That(result.RouteValues!["id"], Is.EqualTo(7));
            Assert.That(_controller.TempData["Success"], Is.EqualTo("Успешно изтри ревюто"));
        }

        [Test]
        public async Task DeleteReview_WhenExceptionThrown_SetsErrorTempDataAndRedirects()
        {
            _mockReviewService.Setup(s => s.GetReviewByIdAsync(1))
                .ReturnsAsync(new ReviewViewModel { Id = 1, IconId = 7 });
            _mockReviewService.Setup(s => s.DeleteReviewAsync(1))
                .ThrowsAsync(new Exception("Delete error"));

            var result = await _controller.DeleteReview(1) as RedirectToActionResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ActionName, Is.EqualTo("Icon"));
            Assert.That(result.ControllerName, Is.EqualTo("Icons"));
            Assert.That(result.RouteValues!["id"], Is.EqualTo(7));
            Assert.That(_controller.TempData["Error"], Is.EqualTo("Възникна грешка при изтриването на ревюто"));
        }

        // UpdateReview
        [Test]
        public async Task UpdateReview_WhenReviewDoesNotExist_ReturnsNotFound()
        {
            _mockReviewService.Setup(s => s.GetReviewByIdAsync(10)).ReturnsAsync((ReviewViewModel?)null);

            var result = await _controller.UpdateReview(10, new ReviewInputModel());

            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task UpdateReview_WhenUpdateReturnsFalse_ReturnsNotFound()
        {
            var model = new ReviewInputModel { Id = 1, Title = "Updated", Description = "New desc" };
            _mockReviewService.Setup(s => s.GetReviewByIdAsync(1))
                .ReturnsAsync(new ReviewViewModel { Id = 1, IconId = 4 });
            _mockReviewService.Setup(s => s.UpdateReviewAsync(1, It.IsAny<ReviewInputModel>()))
                .ReturnsAsync(false);

            var result = await _controller.UpdateReview(1, model);

            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task UpdateReview_WhenUpdateReturnsTrue_SetsSuccessTempDataAndRedirects()
        {
            var model = new ReviewInputModel { Id = 1, Title = "Updated Title", Description = "Updated Desc" };
            _mockReviewService.Setup(s => s.GetReviewByIdAsync(1))
                .ReturnsAsync(new ReviewViewModel { Id = 1, IconId = 4 });
            _mockReviewService.Setup(s => s.UpdateReviewAsync(1, It.IsAny<ReviewInputModel>()))
                .ReturnsAsync(true);

            var result = await _controller.UpdateReview(1, model) as RedirectToActionResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ActionName, Is.EqualTo("Icon"));
            Assert.That(result.ControllerName, Is.EqualTo("Icons"));
            Assert.That(result.RouteValues!["id"], Is.EqualTo(4));
            Assert.That(_controller.TempData["Success"], Is.EqualTo("Успешно редактира ревюто"));

            _mockReviewService.Verify(s => s.UpdateReviewAsync(1, It.Is<ReviewInputModel>(r =>
                r.Id == 1 &&
                r.Title == "Updated Title" &&
                r.Description == "Updated Desc")), Times.Once);
        }

        [Test]
        public async Task UpdateReview_WhenExceptionThrown_SetsErrorTempDataAndRedirects()
        {
            var model = new ReviewInputModel { Id = 1, Title = "Updated", Description = "New desc" };
            _mockReviewService.Setup(s => s.GetReviewByIdAsync(1))
                .ReturnsAsync(new ReviewViewModel { Id = 1, IconId = 4 });
            _mockReviewService.Setup(s => s.UpdateReviewAsync(1, It.IsAny<ReviewInputModel>()))
                .ThrowsAsync(new Exception("Update error"));

            var result = await _controller.UpdateReview(1, model) as RedirectToActionResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ActionName, Is.EqualTo("Icon"));
            Assert.That(result.ControllerName, Is.EqualTo("Icons"));
            Assert.That(result.RouteValues!["id"], Is.EqualTo(4));
            Assert.That(_controller.TempData["Error"], Is.EqualTo("Възникна грешка при редактирането на ревюто"));
        }
    }
}