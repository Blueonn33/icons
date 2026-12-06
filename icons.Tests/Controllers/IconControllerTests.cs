using icons.Controllers;
using icons.Core.Contracts;
using icons.Core.DTO.Sources.Response;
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
    public class IconsControllerTests
    {
        private Mock<IIconService> _mockIconService;
        private Mock<IReviewService> _mockReviewService;
        private Mock<ISourceService> _mockSourceService;
        private Mock<UserManager<ApplicationUser>> _mockUserManager;
        private Mock<ICloudinaryService> _mockCloudinary;
        private Mock<ILogger<IconsController>> _mockLogger;
        private IconsController _controller;

        [SetUp]
        public void SetUp()
        {
            _mockIconService = new Mock<IIconService>();
            _mockReviewService = new Mock<IReviewService>();
            _mockSourceService = new Mock<ISourceService>();
            _mockCloudinary = new Mock<ICloudinaryService>();
            _mockLogger = new Mock<ILogger<IconsController>>();

            var userStoreMock = new Mock<IUserStore<ApplicationUser>>();
            _mockUserManager = new Mock<UserManager<ApplicationUser>>(
                userStoreMock.Object, null!, null!, null!, null!, null!, null!, null!, null!);

            _controller = new IconsController(
                _mockIconService.Object,
                _mockReviewService.Object,
                _mockSourceService.Object,
                _mockUserManager.Object,
                _mockCloudinary.Object,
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

        private void SetLoggedInUser(string userId)
        {
            var claims = new List<Claim> { new Claim(ClaimTypes.NameIdentifier, userId) };
            var identity = new ClaimsIdentity(claims, "TestAuth");
            _controller.ControllerContext.HttpContext.User = new ClaimsPrincipal(identity);
        }

        private IFormFile CreateFakeFormFile(string fileName = "test.png", int length = 1024)
        {
            var stream = new MemoryStream(new byte[length]);
            return new FormFile(stream, 0, length, "ImageFile", fileName);
        }

        // Index
        [Test]
        public async Task Index_WhenNoIconsAndNoSearchTerm_ReturnsNoIconsView()
        {
            var emptyModel = new IconsAllViewModel
            {
                GetAllIcons = new PaginatedList<IconViewModel>(new List<IconViewModel>(), 0, 1, 10)
            };

            _mockIconService
                .Setup(s => s.GetAllIconsSortedAsync(EnumIconSortOptions.DateDesc, 1, It.IsAny<int>(), null))
                .ReturnsAsync(emptyModel);

            var result = await _controller.Index(null, null) as ViewResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ViewName, Is.EqualTo("NoIcons"));
        }

        [Test]
        public async Task Index_WhenIconsExist_ReturnsDefaultViewWithModel()
        {
            var items = new List<IconViewModel> { new IconViewModel { Id = 1, Title = "Nozel" } };
            var expectedModel = new IconsAllViewModel
            {
                GetAllIcons = new PaginatedList<IconViewModel>(items, 1, 2, 10),
                SearchTerm = "Nozel"
            };

            _mockIconService
                .Setup(s => s.GetAllIconsSortedAsync(EnumIconSortOptions.RatingDesc, 2, It.IsAny<int>(), "Nozel"))
                .ReturnsAsync(expectedModel);

            var result = await _controller.Index(2, "Nozel", EnumIconSortOptions.RatingDesc) as ViewResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Model, Is.EqualTo(expectedModel));
        }

        // Icon
        [Test]
        [TestCase(0)]
        [TestCase(-1)]
        public async Task Icon_WhenIdIsInvalid_ReturnsNotFound(int invalidId)
        {
            var result = await _controller.Icon(invalidId);

            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task Icon_WhenIconDoesNotExist_ReturnsNotFound()
        {
            _mockIconService.Setup(s => s.GetIconByIdAsync(99)).ReturnsAsync((IconDetailsViewModel?)null);

            var result = await _controller.Icon(99);

            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task Icon_WhenIconExistsAndUserIsOwner_ReturnsViewWithShowCreateTrue()
        {
            var user = new ApplicationUser { Id = "user-1", Name = "Nozel" };
            SetLoggedInUser(user.Id);

            var iconModel = new IconDetailsViewModel
            {
                Id = 1,
                Title = "Yami Sukehiro",
                UserId = "user-1",
                Reviews = new(),
                Sources = new()
            };

            _mockIconService.Setup(s => s.GetIconByIdAsync(1)).ReturnsAsync(iconModel);
            _mockSourceService.Setup(s => s.GetAllSourcesByIconIdAsync(1))
                .ReturnsAsync(new GetAllSourcesResponseData
                {
                    Sources = new List<GetSourceResponseData>
                    {
                        new GetSourceResponseData { Name = "Wiki", SourceUrl = "https://wiki.test" }
                    }
                });
            _mockReviewService.Setup(s => s.GetAllReviewsByIconIdSortedAsync(1, EnumReviewSortOptions.DateDesc))
                .ReturnsAsync(new List<ReviewViewModel>());
            _mockUserManager.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
                .ReturnsAsync(user);

            var result = await _controller.Icon(1) as ViewResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(_controller.ViewBag.ShowCreate, Is.True);
            Assert.That(result!.Model, Is.EqualTo(iconModel));
        }

        [Test]
        public async Task Icon_WhenIconExistsAndUserIsNotOwner_ReturnsViewWithShowCreateFalse()
        {
            var user = new ApplicationUser { Id = "other-user", Name = "Asta" };
            SetLoggedInUser(user.Id);

            var iconModel = new IconDetailsViewModel
            {
                Id = 1,
                Title = "Yami Sukehiro",
                UserId = "user-1",
                Reviews = new(),
                Sources = new()
            };

            _mockIconService.Setup(s => s.GetIconByIdAsync(1)).ReturnsAsync(iconModel);
            _mockSourceService.Setup(s => s.GetAllSourcesByIconIdAsync(1))
                .ReturnsAsync(new GetAllSourcesResponseData { Sources = new List<GetSourceResponseData>() });
            _mockReviewService.Setup(s => s.GetAllReviewsByIconIdSortedAsync(1, EnumReviewSortOptions.DateDesc))
                .ReturnsAsync(new List<ReviewViewModel>());
            _mockUserManager.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
                .ReturnsAsync(user);

            var result = await _controller.Icon(1) as ViewResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(_controller.ViewBag.ShowCreate, Is.False);
        }

        // Create
        [Test]
        public void Create_Get_ReturnsDefaultView()
        {
            var result = _controller.Create() as ViewResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ViewName, Is.Null);
        }

        // CreateIcon
        [Test]
        public async Task CreateIcon_WhenModelStateIsInvalid_ReturnsCreateViewWithModel()
        {
            _controller.ModelState.AddModelError("Title", "Required");
            var model = new IconInputModel { Title = "" };

            var result = await _controller.CreateIcon(model) as ViewResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ViewName, Is.EqualTo("Create"));
            Assert.That(result.Model, Is.EqualTo(model));
        }

        [Test]
        public async Task CreateIcon_WhenUserIsNull_ReturnsNotFound()
        {
            _mockUserManager.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
                .ReturnsAsync((ApplicationUser?)null);

            var result = await _controller.CreateIcon(new IconInputModel());

            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task CreateIcon_WhenValid_UploadsImageAddsIconSetsSuccessTempDataAndRedirects()
        {
            var user = new ApplicationUser { Id = "user-1" };
            var file = CreateFakeFormFile();
            var model = new IconInputModel { Title = "Nozel", Description = "Desc", ImageFile = file };

            _mockUserManager.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>())).ReturnsAsync(user);
            _mockCloudinary.Setup(c => c.UploadImageAsync(file, "icons")).ReturnsAsync("https://img.url/1.png");

            var result = await _controller.CreateIcon(model) as RedirectToActionResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ActionName, Is.EqualTo("Index"));
            Assert.That(_controller.TempData["Success"], Is.EqualTo("Успешно създаде икона"));
            _mockIconService.Verify(s => s.AddIconAsync(It.Is<IconInputModel>(i =>
                i.ImageUrl == "https://img.url/1.png" && i.UserId == user.Id)), Times.Once);
        }

        [Test]
        public async Task CreateIcon_WhenExceptionThrown_SetsErrorTempDataAndRedirects()
        {
            var user = new ApplicationUser { Id = "user-1" };
            var file = CreateFakeFormFile();
            var model = new IconInputModel { Title = "Nozel", Description = "Desc", ImageFile = file };

            _mockUserManager.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>())).ReturnsAsync(user);
            _mockCloudinary.Setup(c => c.UploadImageAsync(file, "icons")).ThrowsAsync(new Exception("Error"));

            var result = await _controller.CreateIcon(model) as RedirectToActionResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ActionName, Is.EqualTo("Index"));
            Assert.That(_controller.TempData["Error"], Is.EqualTo("Възникна грешка при създаването на иконата"));
        }

        // DeleteIcon
        [Test]
        [TestCase(0)]
        [TestCase(-3)]
        public async Task DeleteIcon_WhenIdIsInvalid_ReturnsNotFound(int invalidId)
        {
            var result = await _controller.DeleteIcon(invalidId);

            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task DeleteIcon_WhenServiceReturnsFalse_ReturnsNotFound()
        {
            _mockIconService.Setup(s => s.DeleteIconAsync(5)).ReturnsAsync(false);

            var result = await _controller.DeleteIcon(5);

            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task DeleteIcon_WhenServiceReturnsTrue_SetsSuccessTempDataAndRedirects()
        {
            _mockIconService.Setup(s => s.DeleteIconAsync(1)).ReturnsAsync(true);

            var result = await _controller.DeleteIcon(1) as RedirectToActionResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ActionName, Is.EqualTo("Index"));
            Assert.That(_controller.TempData["Success"], Is.EqualTo("Успешно изтри иконата"));
        }

        [Test]
        public async Task DeleteIcon_WhenExceptionThrown_SetsErrorTempDataAndRedirects()
        {
            _mockIconService.Setup(s => s.DeleteIconAsync(1)).ThrowsAsync(new Exception("DB error"));

            var result = await _controller.DeleteIcon(1) as RedirectToActionResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ActionName, Is.EqualTo("Index"));
            Assert.That(_controller.TempData["Error"], Is.EqualTo("Възникна грешка при изтриването на иконата"));
        }

        // Update
        [Test]
        [TestCase(0)]
        [TestCase(-1)]
        public async Task Update_Get_WhenIdIsInvalid_ReturnsNotFound(int invalidId)
        {
            var result = await _controller.Update(invalidId);

            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task Update_Get_WhenUserIsNotOwner_ReturnsNotFound()
        {
            _mockIconService.Setup(s => s.GetIconByIdAsync(1))
                .ReturnsAsync(new IconDetailsViewModel { Id = 1, UserId = "owner-1" });
            _mockUserManager.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
                .ReturnsAsync(new ApplicationUser { Id = "other-user" });

            var result = await _controller.Update(1);

            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task Update_Get_WhenUserIsOwner_ReturnsViewWithModel()
        {
            var icon = new IconDetailsViewModel
            {
                Id = 1,
                Title = "Nozel",
                ImageUrl = "img.png",
                Description = "Desc",
                UserId = "user-1"
            };

            _mockIconService.Setup(s => s.GetIconByIdAsync(1)).ReturnsAsync(icon);
            _mockUserManager.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
                .ReturnsAsync(new ApplicationUser { Id = "user-1" });

            var result = await _controller.Update(1) as ViewResult;

            Assert.That(result, Is.Not.Null);
            var model = result!.Model as IconUpdateInputModel;
            Assert.That(model, Is.Not.Null);
            Assert.That(model!.Id, Is.EqualTo(1));
            Assert.That(model.Title, Is.EqualTo("Nozel"));
        }

        // UpdateIcon
        [Test]
        public async Task UpdateIcon_WhenModelStateIsInvalid_ReturnsUpdateViewWithModel()
        {
            _controller.ModelState.AddModelError("Title", "Required");
            var model = new IconUpdateInputModel { Id = 1, Title = "" };

            var result = await _controller.UpdateIcon(1, model) as ViewResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ViewName, Is.EqualTo("Update"));
            Assert.That(result.Model, Is.EqualTo(model));
        }

        [Test]
        public async Task UpdateIcon_WithNewImage_UploadsNewImageAndRedirects()
        {
            var file = CreateFakeFormFile();
            var existingIcon = new IconDetailsViewModel { Id = 1, ImageUrl = "old.png" };
            var model = new IconUpdateInputModel { Id = 1, Title = "New", Description = "Desc", ImageFile = file };

            _mockIconService.Setup(s => s.GetIconByIdAsync(1)).ReturnsAsync(existingIcon);
            _mockCloudinary.Setup(c => c.UploadImageAsync(file, "icons")).ReturnsAsync("new.png");
            _mockIconService.Setup(s => s.UpdateIconAsync(1, It.IsAny<IconUpdateInputModel>())).ReturnsAsync(true);

            var result = await _controller.UpdateIcon(1, model) as RedirectToActionResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ActionName, Is.EqualTo("Index"));
            Assert.That(_controller.TempData["Success"], Is.EqualTo("Успешно редактира иконата"));
            _mockIconService.Verify(s => s.UpdateIconAsync(1, It.Is<IconUpdateInputModel>(m => m.ImageUrl == "new.png")), Times.Once);
        }

        [Test]
        public async Task UpdateIcon_WithoutNewImage_KeepsOldImageUrlAndRedirects()
        {
            var existingIcon = new IconDetailsViewModel { Id = 1, ImageUrl = "old.png" };
            var model = new IconUpdateInputModel { Id = 1, Title = "New", Description = "Desc", ImageFile = null };

            _mockIconService.Setup(s => s.GetIconByIdAsync(1)).ReturnsAsync(existingIcon);
            _mockIconService.Setup(s => s.UpdateIconAsync(1, It.IsAny<IconUpdateInputModel>())).ReturnsAsync(true);

            var result = await _controller.UpdateIcon(1, model) as RedirectToActionResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ActionName, Is.EqualTo("Index"));
            _mockCloudinary.Verify(c => c.UploadImageAsync(It.IsAny<IFormFile>(), It.IsAny<string>()), Times.Never);
            _mockIconService.Verify(s => s.UpdateIconAsync(1, It.Is<IconUpdateInputModel>(m => m.ImageUrl == "old.png")), Times.Once);
        }

        [Test]
        public async Task UpdateIcon_WhenServiceReturnsFalse_ReturnsNotFound()
        {
            var existingIcon = new IconDetailsViewModel { Id = 1, ImageUrl = "old.png" };
            var model = new IconUpdateInputModel { Id = 1, Title = "New", Description = "Desc" };

            _mockIconService.Setup(s => s.GetIconByIdAsync(1)).ReturnsAsync(existingIcon);
            _mockIconService.Setup(s => s.UpdateIconAsync(1, It.IsAny<IconUpdateInputModel>())).ReturnsAsync(false);

            var result = await _controller.UpdateIcon(1, model);

            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task UpdateIcon_WhenExceptionThrown_SetsErrorTempDataAndRedirects()
        {
            var existingIcon = new IconDetailsViewModel { Id = 1, ImageUrl = "old.png" };
            var model = new IconUpdateInputModel { Id = 1, Title = "New", Description = "Desc" };

            _mockIconService.Setup(s => s.GetIconByIdAsync(1)).ReturnsAsync(existingIcon);
            _mockIconService.Setup(s => s.UpdateIconAsync(1, It.IsAny<IconUpdateInputModel>()))
                .ThrowsAsync(new Exception("Update error"));

            var result = await _controller.UpdateIcon(1, model) as RedirectToActionResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ActionName, Is.EqualTo("Index"));
            Assert.That(_controller.TempData["Error"], Is.EqualTo("Възникна грешка при редактирането на иконата"));
        }

        [Test]
        public async Task Index_WhenNoIconsButSearchTermProvided_ReturnsDefaultViewWithModel()
        {
            var emptySearchModel = new IconsAllViewModel
            {
                GetAllIcons = new PaginatedList<IconViewModel>(new List<IconViewModel>(), 0, 1, 10),
                SearchTerm = "NonExistent"
            };

            _mockIconService
                .Setup(s => s.GetAllIconsSortedAsync(EnumIconSortOptions.DateDesc, 1, It.IsAny<int>(), "NonExistent"))
                .ReturnsAsync(emptySearchModel);

            var result = await _controller.Index(null, "NonExistent") as ViewResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ViewName, Is.Null);
            Assert.That(result.Model, Is.EqualTo(emptySearchModel));
        }

        [Test]
        public async Task Icon_WhenUserIsNotLoggedIn_ReturnsViewWithShowCreateFalse()
        {
            var iconModel = new IconDetailsViewModel
            {
                Id = 1,
                Title = "Yami Sukehiro",
                UserId = "user-1",
                Reviews = new(),
                Sources = new()
            };

            _mockIconService.Setup(s => s.GetIconByIdAsync(1)).ReturnsAsync(iconModel);
            _mockSourceService.Setup(s => s.GetAllSourcesByIconIdAsync(1))
                .ReturnsAsync(new GetAllSourcesResponseData { Sources = new List<GetSourceResponseData>() });
            _mockReviewService.Setup(s => s.GetAllReviewsByIconIdSortedAsync(1, EnumReviewSortOptions.DateDesc))
                .ReturnsAsync(new List<ReviewViewModel>());
            _mockUserManager.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
                .ReturnsAsync((ApplicationUser?)null);

            var result = await _controller.Icon(1) as ViewResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(_controller.ViewBag.ShowCreate, Is.False);
        }

        [Test]
        public async Task Update_Get_WhenIconDoesNotExist_ReturnsNotFound()
        {
            _mockIconService.Setup(s => s.GetIconByIdAsync(99)).ReturnsAsync((IconDetailsViewModel?)null);
            _mockUserManager.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
                .ReturnsAsync(new ApplicationUser { Id = "user-1" });

            var result = await _controller.Update(99);

            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task UpdateIcon_WhenImageFileIsEmpty_KeepsOldImageUrlAndRedirects()
        {
            var emptyFile = CreateFakeFormFile("empty.png", 0);
            var existingIcon = new IconDetailsViewModel { Id = 1, ImageUrl = "old.png" };
            var model = new IconUpdateInputModel
            {
                Id = 1,
                Title = "New",
                Description = "Desc",
                ImageFile = emptyFile
            };

            _mockIconService.Setup(s => s.GetIconByIdAsync(1)).ReturnsAsync(existingIcon);
            _mockIconService.Setup(s => s.UpdateIconAsync(1, It.IsAny<IconUpdateInputModel>())).ReturnsAsync(true);

            var result = await _controller.UpdateIcon(1, model) as RedirectToActionResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ActionName, Is.EqualTo("Index"));
            _mockCloudinary.Verify(c => c.UploadImageAsync(It.IsAny<IFormFile>(), It.IsAny<string>()), Times.Never);
            _mockIconService.Verify(s => s.UpdateIconAsync(1, It.Is<IconUpdateInputModel>(m => m.ImageUrl == "old.png")), Times.Once);
        }
    }
}