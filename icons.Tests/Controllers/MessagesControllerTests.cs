using icons.Controllers;
using icons.Core.Contracts;
using icons.Core.DTO.Messages.Request;
using icons.Core.DTO.Messages.Response;
using icons.Core.ViewModels.Messages;
using icons.Data.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Logging;
using Moq;
using System.Globalization;
using System.Security.Claims;

namespace icons.Tests.Controllers
{
    [TestFixture]
    public class MessagesControllerTests
    {
        private Mock<IMessageService> _mockMessageService;
        private Mock<UserManager<ApplicationUser>> _mockUserManager;
        private Mock<ILogger<MessagesController>> _mockLogger;
        private MessagesController _controller;

        [SetUp]
        public void SetUp()
        {
            _mockMessageService = new Mock<IMessageService>();
            _mockLogger = new Mock<ILogger<MessagesController>>();

            var userStoreMock = new Mock<IUserStore<ApplicationUser>>();
            _mockUserManager = new Mock<UserManager<ApplicationUser>>(
                userStoreMock.Object, null!, null!, null!, null!, null!, null!, null!, null!);

            _controller = new MessagesController(
                _mockMessageService.Object,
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

        // Index
        [Test]
        public async Task Index_WhenSenderIsNull_ReturnsNotFound()
        {
            _mockUserManager.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
                .ReturnsAsync((ApplicationUser?)null);
            _mockUserManager.Setup(u => u.FindByIdAsync("receiver-1"))
                .ReturnsAsync(new ApplicationUser { Id = "receiver-1", Name = "Receiver" });

            var result = await _controller.Index("receiver-1");

            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task Index_WhenReceiverIsNull_ReturnsNotFound()
        {
            _mockUserManager.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
                .ReturnsAsync(new ApplicationUser { Id = "sender-1", Name = "Sender" });
            _mockUserManager.Setup(u => u.FindByIdAsync("missing-user"))
                .ReturnsAsync((ApplicationUser?)null);

            var result = await _controller.Index("missing-user");

            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task Index_WhenValid_MapsSentAndReceivedMessagesAndReturnsViewWithModel()
        {
            var sender = new ApplicationUser
            {
                Id = "sender-1",
                Name = "Sender",
                ProfilePictureUrl = "sender.png"
            };
            var receiver = new ApplicationUser
            {
                Id = "receiver-2",
                Name = "Receiver",
                ProfilePictureUrl = "receiver.png"
            };

            var sentTime1 = new DateTime(2026, 12, 6, 14, 0, 0);
            var sentTime2 = new DateTime(2026, 12, 6, 14, 5, 0);

            var responseDto = new GetAllMessagesResponseData
            {
                Messages = new List<GetMessageResponseData>
                {
                    new GetMessageResponseData
                    {
                        SenderId = "sender-1",
                        Content = "Hi!",
                        SentTime = sentTime1
                    },
                    new GetMessageResponseData
                    {
                        SenderId = "receiver-2",
                        Content = "Hey!",
                        SentTime = sentTime2
                    }
                }
            };

            _mockUserManager.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>())).ReturnsAsync(sender);
            _mockUserManager.Setup(u => u.FindByIdAsync("receiver-2")).ReturnsAsync(receiver);
            _mockMessageService.Setup(s => s.GetAllMessagesByChatIdsAsync("sender-1", "receiver-2"))
                .ReturnsAsync(responseDto);

            var result = await _controller.Index("receiver-2") as ViewResult;

            Assert.That(result, Is.Not.Null);
            var model = result!.Model as AllMessagesViewModel;
            Assert.That(model, Is.Not.Null);

            var messages = model!.Messages.ToList();

            Assert.That(model.ReceiverId, Is.EqualTo("receiver-2"));
            Assert.That(model.ReceiverName, Is.EqualTo("Receiver"));
            Assert.That(model.ReceiverProfilePic, Is.EqualTo("receiver.png"));
            Assert.That(messages.Count, Is.EqualTo(2));

            Assert.That(messages[0], Is.InstanceOf<MessageSenderViewModel>());
            Assert.That(messages[0].Content, Is.EqualTo("Hi!"));
            Assert.That(messages[0].ProfilePic, Is.EqualTo("sender.png"));
            Assert.That(messages[0].SentTime, Is.EqualTo(sentTime1.ToString(new CultureInfo("bg-BG"))));

            Assert.That(messages[1], Is.InstanceOf<MessageReceiverViewModel>());
            Assert.That(messages[1].Content, Is.EqualTo("Hey!"));
            Assert.That(messages[1].ProfilePic, Is.EqualTo("receiver.png"));
            Assert.That(messages[1].SentTime, Is.EqualTo(sentTime2.ToString(new CultureInfo("bg-BG"))));
        }

        // CreateMessage
        [Test]
        public async Task CreateMessage_WhenSenderOrReceiverIsNull_ReturnsNotFound()
        {
            var model = new MessageInputModel { ReceiverId = "receiver-2", Content = "Hello" };
            _mockUserManager.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
                .ReturnsAsync((ApplicationUser?)null);
            _mockUserManager.Setup(u => u.FindByIdAsync("receiver-2"))
                .ReturnsAsync(new ApplicationUser { Id = "receiver-2" });

            var result = await _controller.CreateMessage(model);

            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task CreateMessage_WhenModelStateIsInvalid_RedirectsToIndexWithoutCallingService()
        {
            var model = new MessageInputModel { ReceiverId = "receiver-2", Content = "" };
            _controller.ModelState.AddModelError("Content", "Required");

            _mockUserManager.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
                .ReturnsAsync(new ApplicationUser { Id = "sender-1" });
            _mockUserManager.Setup(u => u.FindByIdAsync("receiver-2"))
                .ReturnsAsync(new ApplicationUser { Id = "receiver-2" });

            var result = await _controller.CreateMessage(model) as RedirectToActionResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ActionName, Is.EqualTo("Index"));
            Assert.That(result.RouteValues!["receiverId"], Is.EqualTo("receiver-2"));
            _mockMessageService.Verify(s => s.AddMessageAsync(It.IsAny<AddMessageRequestData>()), Times.Never);
        }

        [Test]
        public async Task CreateMessage_WhenValid_CallsAddMessageAndRedirectsToIndex()
        {
            var model = new MessageInputModel { ReceiverId = "receiver-2", Content = "Hello!" };
            _mockUserManager.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
                .ReturnsAsync(new ApplicationUser { Id = "sender-1" });
            _mockUserManager.Setup(u => u.FindByIdAsync("receiver-2"))
                .ReturnsAsync(new ApplicationUser { Id = "receiver-2" });

            var result = await _controller.CreateMessage(model) as RedirectToActionResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ActionName, Is.EqualTo("Index"));
            Assert.That(result.RouteValues!["receiverId"], Is.EqualTo("receiver-2"));
            _mockMessageService.Verify(s => s.AddMessageAsync(It.Is<AddMessageRequestData>(m =>
                m.Content == "Hello!" &&
                m.SenderId == "sender-1" &&
                m.ReceiverId == "receiver-2")), Times.Once);
        }

        [Test]
        public async Task CreateMessage_WhenServiceThrowsException_SetsErrorTempDataAndRedirectsToIndex()
        {
            var model = new MessageInputModel { ReceiverId = "receiver-2", Content = "Hello!" };
            _mockUserManager.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
                .ReturnsAsync(new ApplicationUser { Id = "sender-1" });
            _mockUserManager.Setup(u => u.FindByIdAsync("receiver-2"))
                .ReturnsAsync(new ApplicationUser { Id = "receiver-2" });
            _mockMessageService.Setup(s => s.AddMessageAsync(It.IsAny<AddMessageRequestData>()))
                .ThrowsAsync(new Exception("Send error"));

            var result = await _controller.CreateMessage(model) as RedirectToActionResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ActionName, Is.EqualTo("Index"));
            Assert.That(result.RouteValues!["receiverId"], Is.EqualTo("receiver-2"));
            Assert.That(_controller.TempData["Error"], Is.EqualTo("Възникна грешка при изпращането на съобщение"));
        }
    }
}