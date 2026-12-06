using icons.Data;
using icons.Data.Common;
using icons.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace icons.Tests.Repositories
{
    [TestFixture]
    public class NoteRepositoryTests
    {
        private ApplicationDbContext _context;
        private NoteRepository _repository;

        [SetUp]
        public void SetUp()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: $"TestNotesDb_{Guid.NewGuid()}")
                .Options;

            _context = new ApplicationDbContext(options);
            _repository = new NoteRepository(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public async Task GetAllNotesByUserIdAsync_ReturnsOnlyNotesForSpecifiedReceiver()
        {
            var note1 = new Note
            {
                Id = 1,
                Content = "Note 1 for target user",
                SenderId = "sender-1",
                ReceiverId = "target-user"
            };

            var note2 = new Note
            {
                Id = 2,
                Content = "Note 2 for target user",
                SenderId = "sender-2",
                ReceiverId = "target-user"
            };

            var otherUserNote = new Note
            {
                Id = 3,
                Content = "Note for another user",
                SenderId = "target-user",
                ReceiverId = "other-user"
            };

            await _context.Notes.AddRangeAsync(note1, note2, otherUserNote);
            await _context.SaveChangesAsync();

            var result = (await _repository.GetAllNotesByUserIdAsync("target-user")).ToList();

            Assert.That(result.Count, Is.EqualTo(2));
            Assert.That(result.All(n => n.ReceiverId == "target-user"), Is.True);
            Assert.That(result.Select(n => n.Content), Is.EquivalentTo(new[]
            {
                "Note 1 for target user",
                "Note 2 for target user"
            }));
        }

        [Test]
        public async Task GetAllNotesByUserIdAsync_WhenNoNotesForUser_ReturnsEmptyCollection()
        {
            var otherUserNote = new Note
            {
                Id = 1,
                Content = "Unrelated note",
                SenderId = "sender-1",
                ReceiverId = "other-user"
            };

            await _context.Notes.AddAsync(otherUserNote);
            await _context.SaveChangesAsync();

            var result = await _repository.GetAllNotesByUserIdAsync("user-without-notes");

            Assert.That(result, Is.Empty);
        }
    }
}