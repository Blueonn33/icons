using AutoMapper;
using icons.Core.DTO.Notes.Request;
using icons.Core.Services;
using icons.Data.Common;
using icons.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace icons.Tests.Services
{
    [TestFixture]
    public class NoteServiceTests
    {
        private Mock<INoteRepository> _mockNoteRepository;
        private Mock<UserManager<ApplicationUser>> _mockUserManager;
        private IMapper _mapper;
        private NoteService _noteService;

        [SetUp]
        public void SetUp()
        {
            _mockNoteRepository = new Mock<INoteRepository>();

            var userStoreMock = new Mock<IUserStore<ApplicationUser>>();
            _mockUserManager = new Mock<UserManager<ApplicationUser>>(
                userStoreMock.Object, null!, null!, null!, null!, null!, null!, null!, null!);

            var mapperConfig = new MapperConfiguration(cfg =>
            {
                cfg.AddMaps(typeof(NoteService).Assembly);
            }, NullLoggerFactory.Instance);

            _mapper = mapperConfig.CreateMapper();

            _noteService = new NoteService(
                _mockNoteRepository.Object,
                _mockUserManager.Object,
                _mapper);
        }

        private ApplicationUser CreateSampleUser(string id = "user-1")
        {
            return new ApplicationUser
            {
                Id = id,
                Name = "Nozel Silva",
                UserName = "nozel@test.com",
                ProfilePictureUrl = "url1"
            };
        }

        private List<Note> CreateSampleNotes()
        {
            return new List<Note>
            {
                new Note
                {
                    Id = 1,
                    Content = "Първа бележка",
                    SenderId = "sender-1",
                    ReceiverId = "user-1"
                },
                new Note
                {
                    Id = 2,
                    Content = "Втора бележка",
                    SenderId = "sender-2",
                    ReceiverId = "user-1"
                }
            };
        }


        // GetNoteByIdAsync
        [Test]
        public async Task GetNoteByIdAsync_WhenNoteDoesNotExist_ReturnsNull()
        {
            // Arrange
            int invalidNoteId = 999;
            _mockNoteRepository
                .Setup(r => r.GetByIdAsync(invalidNoteId))
                .ReturnsAsync((Note?)null!);

            // Act
            var result = await _noteService.GetNoteByIdAsync(invalidNoteId);

            // Assert
            Assert.That(result, Is.Null);
            _mockNoteRepository.Verify(r => r.GetByIdAsync(invalidNoteId), Times.Once);
        }

        [Test]
        public async Task GetNoteByIdAsync_WhenNoteExists_ReturnsMappedGetNoteResponseData()
        {
            // Arrange
            var note = CreateSampleNotes().First();
            _mockNoteRepository
                .Setup(r => r.GetByIdAsync(note.Id))
                .ReturnsAsync(note);

            // Act
            var result = await _noteService.GetNoteByIdAsync(note.Id);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Id, Is.EqualTo(note.Id));
            Assert.That(result.Content, Is.EqualTo(note.Content));
            Assert.That(result.SenderId, Is.EqualTo(note.SenderId));
            Assert.That(result.ReceiverId, Is.EqualTo(note.ReceiverId));
            _mockNoteRepository.Verify(r => r.GetByIdAsync(note.Id), Times.Once);
        }


        // AddNoteAsync
        [Test]
        public async Task AddNoteAsync_MapsRequestDataAndSavesNote()
        {
            // Arrange
            var requestData = new AddNoteRequestData
            {
                Content = "Нова тестова бележка",
                SenderId = "sender-1",
                ReceiverId = "user-1"
            };

            // Act
            await _noteService.AddNoteAsync(requestData);

            // Assert
            _mockNoteRepository.Verify(r => r.AddAsync(It.Is<Note>(n =>
                n.Content == requestData.Content &&
                n.SenderId == requestData.SenderId &&
                n.ReceiverId == requestData.ReceiverId)), Times.Once);

            _mockNoteRepository.Verify(r => r.SaveAsync(), Times.Once);
        }


        // DeleteNoteAsync
        [Test]
        public async Task DeleteNoteAsync_WhenNoteDoesNotExist_ReturnsFalse()
        {
            // Arrange
            int invalidNoteId = 999;
            _mockNoteRepository
                .Setup(r => r.GetByIdAsync(invalidNoteId))
                .ReturnsAsync((Note?)null!);

            // Act
            var result = await _noteService.DeleteNoteAsync(invalidNoteId);

            // Assert
            Assert.That(result, Is.False);
            _mockNoteRepository.Verify(r => r.Delete(It.IsAny<Note>()), Times.Never);
            _mockNoteRepository.Verify(r => r.SaveAsync(), Times.Never);
        }

        [Test]
        public async Task DeleteNoteAsync_WhenNoteExists_DeletesNoteAndReturnsTrue()
        {
            // Arrange
            var note = CreateSampleNotes().First();
            _mockNoteRepository
                .Setup(r => r.GetByIdAsync(note.Id))
                .ReturnsAsync(note);

            // Act
            var result = await _noteService.DeleteNoteAsync(note.Id);

            // Assert
            Assert.That(result, Is.True);
            _mockNoteRepository.Verify(r => r.Delete(note), Times.Once);
            _mockNoteRepository.Verify(r => r.SaveAsync(), Times.Once);
        }


        // GetAllNotesByUserIdAsync
        [Test]
        public void GetAllNotesByUserIdAsync_WhenUserDoesNotExist_ThrowsKeyNotFoundException()
        {
            // Arrange
            string invalidUserId = "invalid-user";
            _mockUserManager
                .Setup(m => m.FindByIdAsync(invalidUserId))
                .ReturnsAsync((ApplicationUser?)null);

            // Act & Assert
            var ex = Assert.ThrowsAsync<KeyNotFoundException>(async () =>
                await _noteService.GetAllNotesByUserIdAsync(invalidUserId));

            Assert.That(ex!.Message, Is.EqualTo("Потребителят не е открит"));
            _mockNoteRepository.Verify(r => r.GetAllNotesByUserIdAsync(It.IsAny<string>()), Times.Never);
        }

        [Test]
        public async Task GetAllNotesByUserIdAsync_WhenUserExistsButHasNoNotes_ReturnsEmptyNotesCollection()
        {
            // Arrange
            var user = CreateSampleUser();
            _mockUserManager
                .Setup(m => m.FindByIdAsync(user.Id))
                .ReturnsAsync(user);

            _mockNoteRepository
                .Setup(r => r.GetAllNotesByUserIdAsync(user.Id))
                .ReturnsAsync(new List<Note>());

            // Act
            var result = await _noteService.GetAllNotesByUserIdAsync(user.Id);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Notes, Is.Empty);
            _mockNoteRepository.Verify(r => r.GetAllNotesByUserIdAsync(user.Id), Times.Once);
        }

        [Test]
        public async Task GetAllNotesByUserIdAsync_WhenUserExistsAndHasNotes_ReturnsMappedNotesResponseData()
        {
            // Arrange
            var user = CreateSampleUser();
            var notes = CreateSampleNotes();

            _mockUserManager
                .Setup(m => m.FindByIdAsync(user.Id))
                .ReturnsAsync(user);

            _mockNoteRepository
                .Setup(r => r.GetAllNotesByUserIdAsync(user.Id))
                .ReturnsAsync(notes);

            // Act
            var result = await _noteService.GetAllNotesByUserIdAsync(user.Id);

            // Assert
            Assert.That(result, Is.Not.Null);
            var notesList = result.Notes.ToList();
            Assert.That(notesList, Has.Count.EqualTo(notes.Count));
            Assert.That(notesList[0].Id, Is.EqualTo(notes[0].Id));
            Assert.That(notesList[0].Content, Is.EqualTo(notes[0].Content));
            Assert.That(notesList[1].Id, Is.EqualTo(notes[1].Id));
            Assert.That(notesList[1].Content, Is.EqualTo(notes[1].Content));
            _mockNoteRepository.Verify(r => r.GetAllNotesByUserIdAsync(user.Id), Times.Once);
        }
    }
}
