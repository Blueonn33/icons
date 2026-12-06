using icons.Controllers;
using icons.Core.Contracts;
using icons.Core.DTO.Notes.Request;
using icons.Core.ViewModels.Notes;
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
    public class NotesControllerTests
    {
        private Mock<INoteService> _mockNoteService;
        private Mock<UserManager<ApplicationUser>> _mockUserManager;
        private Mock<ILogger<NotesController>> _mockLogger;
        private NotesController _controller;

        [SetUp]
        public void SetUp()
        {
            _mockNoteService = new Mock<INoteService>();
            _mockLogger = new Mock<ILogger<NotesController>>();

            var userStoreMock = new Mock<IUserStore<ApplicationUser>>();
            _mockUserManager = new Mock<UserManager<ApplicationUser>>(
                userStoreMock.Object, null!, null!, null!, null!, null!, null!, null!, null!);

            _controller = new NotesController(
                _mockNoteService.Object,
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

        // CreateNote
        [Test]
        public async Task CreateNote_WhenUserIsNull_ReturnsNotFound()
        {
            _mockUserManager.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
                .ReturnsAsync((ApplicationUser?)null);

            var result = await _controller.CreateNote(new NoteInputModel());

            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task CreateNote_WhenValid_AddsNoteSetsSuccessTempDataAndRedirects()
        {
            var sender = new ApplicationUser { Id = "sender-1" };
            var model = new NoteInputModel
            {
                Content = "Hello there!",
                ReceiverId = "receiver-2"
            };

            _mockUserManager.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
                .ReturnsAsync(sender);

            var result = await _controller.CreateNote(model) as RedirectToActionResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ActionName, Is.EqualTo("UserProfile"));
            Assert.That(result.ControllerName, Is.EqualTo("Users"));
            Assert.That(result.RouteValues!["id"], Is.EqualTo("receiver-2"));
            Assert.That(_controller.TempData["Success"], Is.EqualTo("Успешно написа бележка"));

            _mockNoteService.Verify(s => s.AddNoteAsync(It.Is<AddNoteRequestData>(n =>
                n.Content == "Hello there!" &&
                n.SenderId == "sender-1" &&
                n.ReceiverId == "receiver-2")), Times.Once);
        }

        [Test]
        public async Task CreateNote_WhenExceptionThrown_SetsErrorTempDataAndRedirects()
        {
            var sender = new ApplicationUser { Id = "sender-1" };
            var model = new NoteInputModel
            {
                Content = "Hello",
                ReceiverId = "receiver-2"
            };

            _mockUserManager.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
                .ReturnsAsync(sender);
            _mockNoteService.Setup(s => s.AddNoteAsync(It.IsAny<AddNoteRequestData>()))
                .ThrowsAsync(new Exception("DB error"));

            var result = await _controller.CreateNote(model) as RedirectToActionResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ActionName, Is.EqualTo("UserProfile"));
            Assert.That(result.ControllerName, Is.EqualTo("Users"));
            Assert.That(result.RouteValues!["id"], Is.EqualTo("receiver-2"));
            Assert.That(_controller.TempData["Error"], Is.EqualTo("Възникна грешка при създаването на бележка"));
        }

        // DeleteNote
        [Test]
        public async Task DeleteNote_WhenServiceReturnsFalse_ReturnsNotFound()
        {
            _mockNoteService.Setup(s => s.DeleteNoteAsync(5)).ReturnsAsync(false);

            var result = await _controller.DeleteNote(5);

            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task DeleteNote_WhenServiceReturnsTrue_RedirectsToUserProfile()
        {
            _mockNoteService.Setup(s => s.DeleteNoteAsync(1)).ReturnsAsync(true);
            _mockUserManager.Setup(u => u.GetUserId(It.IsAny<ClaimsPrincipal>()))
                .Returns("user-123");

            var result = await _controller.DeleteNote(1) as RedirectToActionResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ActionName, Is.EqualTo("UserProfile"));
            Assert.That(result.ControllerName, Is.EqualTo("Users"));
            Assert.That(result.RouteValues!["id"], Is.EqualTo("user-123"));
        }

        [Test]
        public async Task DeleteNote_WhenExceptionThrown_SetsErrorTempDataAndRedirects()
        {
            _mockNoteService.Setup(s => s.DeleteNoteAsync(1))
                .ThrowsAsync(new Exception("Delete failed"));
            _mockUserManager.Setup(u => u.GetUserId(It.IsAny<ClaimsPrincipal>()))
                .Returns("user-123");

            var result = await _controller.DeleteNote(1) as RedirectToActionResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ActionName, Is.EqualTo("UserProfile"));
            Assert.That(result.ControllerName, Is.EqualTo("Users"));
            Assert.That(result.RouteValues!["id"], Is.EqualTo("user-123"));
            Assert.That(_controller.TempData["Error"], Is.EqualTo("Възникна грешка при изтриването на бележката"));
        }
    }
}