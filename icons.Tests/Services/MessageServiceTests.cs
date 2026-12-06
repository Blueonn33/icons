using AutoMapper;
using icons.Core.DTO.Messages.Request;
using icons.Core.DTO.Messages.Response;
using icons.Core.Services;
using icons.Data.Common;
using icons.Data.Models;
using Microsoft.AspNetCore.Identity;
using Moq;

namespace icons.Tests.Services
{
    [TestFixture]
    public class MessageServiceTests
    {
        private Mock<UserManager<ApplicationUser>> _mockUserManager;
        private Mock<IMessageRepository> _mockMessageRepository;
        private Mock<IMapper> _mockMapper;
        private MessageService _service;

        [SetUp]
        public void SetUp()
        {
            var userStoreMock = new Mock<IUserStore<ApplicationUser>>();
            _mockUserManager = new Mock<UserManager<ApplicationUser>>(
                userStoreMock.Object, null!, null!, null!, null!, null!, null!, null!, null!);

            _mockMessageRepository = new Mock<IMessageRepository>();
            _mockMapper = new Mock<IMapper>();

            _service = new MessageService(
                _mockUserManager.Object,
                _mockMessageRepository.Object,
                _mockMapper.Object);
        }

        // AddMessageAsync
        [Test]
        public async Task AddMessageAsync_WhenValid_MapsAddsAndSavesMessage()
        {
            var request = new AddMessageRequestData
            {
                Content = "Hello!",
                SenderId = "sender-1",
                ReceiverId = "receiver-2"
            };
            var mappedMessage = new Message
            {
                Content = "Hello!",
                SenderId = "sender-1",
                ReceiverId = "receiver-2"
            };

            _mockMapper.Setup(m => m.Map<Message>(request)).Returns(mappedMessage);

            await _service.AddMessageAsync(request);

            _mockMapper.Verify(m => m.Map<Message>(request), Times.Once);
            _mockMessageRepository.Verify(r => r.AddAsync(mappedMessage), Times.Once);
            _mockMessageRepository.Verify(r => r.SaveAsync(), Times.Once);
        }

        // GetAllMessagesByChatIdsAsync
        [Test]
        public void GetAllMessagesByChatIdsAsync_WhenSenderIsNull_ThrowsKeyNotFoundException()
        {
            _mockUserManager.Setup(u => u.FindByIdAsync("missing-sender"))
                .ReturnsAsync((ApplicationUser?)null);
            _mockUserManager.Setup(u => u.FindByIdAsync("receiver-2"))
                .ReturnsAsync(new ApplicationUser { Id = "receiver-2" });

            var ex = Assert.ThrowsAsync<KeyNotFoundException>(async () =>
                await _service.GetAllMessagesByChatIdsAsync("missing-sender", "receiver-2"));

            Assert.That(ex!.Message, Is.EqualTo("Потребителят не е открит"));
            _mockMessageRepository.Verify(
                r => r.GetAllMessagesByChatIdsAsync(It.IsAny<string>(), It.IsAny<string>()),
                Times.Never);
        }

        [Test]
        public void GetAllMessagesByChatIdsAsync_WhenReceiverIsNull_ThrowsKeyNotFoundException()
        {
            _mockUserManager.Setup(u => u.FindByIdAsync("sender-1"))
                .ReturnsAsync(new ApplicationUser { Id = "sender-1" });
            _mockUserManager.Setup(u => u.FindByIdAsync("missing-receiver"))
                .ReturnsAsync((ApplicationUser?)null);

            var ex = Assert.ThrowsAsync<KeyNotFoundException>(async () =>
                await _service.GetAllMessagesByChatIdsAsync("sender-1", "missing-receiver"));

            Assert.That(ex!.Message, Is.EqualTo("Потребителят не е открит"));
            _mockMessageRepository.Verify(
                r => r.GetAllMessagesByChatIdsAsync(It.IsAny<string>(), It.IsAny<string>()),
                Times.Never);
        }

        [Test]
        public async Task GetAllMessagesByChatIdsAsync_WhenUsersExist_ReturnsMappedMessagesResponse()
        {
            var sender = new ApplicationUser { Id = "sender-1" };
            var receiver = new ApplicationUser { Id = "receiver-2" };

            var repoMessages = new List<Message>
            {
                new Message { Id = 1, Content = "Hi", SenderId = "sender-1", ReceiverId = "receiver-2" }
            };
            var mappedDtos = new List<GetMessageResponseData>
            {
                new GetMessageResponseData { Content = "Hi", SenderId = "sender-1" }
            };

            _mockUserManager.Setup(u => u.FindByIdAsync("sender-1")).ReturnsAsync(sender);
            _mockUserManager.Setup(u => u.FindByIdAsync("receiver-2")).ReturnsAsync(receiver);
            _mockMessageRepository
                .Setup(r => r.GetAllMessagesByChatIdsAsync("sender-1", "receiver-2"))
                .ReturnsAsync(repoMessages);
            _mockMapper
                .Setup(m => m.Map<IEnumerable<GetMessageResponseData>>(repoMessages))
                .Returns(mappedDtos);

            var result = await _service.GetAllMessagesByChatIdsAsync("sender-1", "receiver-2");

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Messages, Is.EqualTo(mappedDtos));
            _mockMessageRepository.Verify(r => r.GetAllMessagesByChatIdsAsync("sender-1", "receiver-2"), Times.Once);
            _mockMapper.Verify(m => m.Map<IEnumerable<GetMessageResponseData>>(repoMessages), Times.Once);
        }
    }
}