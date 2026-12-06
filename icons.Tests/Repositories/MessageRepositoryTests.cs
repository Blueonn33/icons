using icons.Data;
using icons.Data.Common;
using icons.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace icons.Tests.Repositories
{
    [TestFixture]
    public class MessageRepositoryTests
    {
        private ApplicationDbContext _context;
        private MessageRepository _repository;

        [SetUp]
        public void SetUp()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: $"TestMessagesDb_{Guid.NewGuid()}")
                .Options;

            _context = new ApplicationDbContext(options);
            _repository = new MessageRepository(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public async Task GetAllMessagesByChatIdsAsync_ReturnsMessagesInBothDirectionsOrderedBySentTimeWithNavigationProperties()
        {
            var userA = new ApplicationUser { Id = "user-a", UserName = "usera@test.com", Name = "User A" };
            var userB = new ApplicationUser { Id = "user-b", UserName = "userb@test.com", Name = "User B" };
            var userC = new ApplicationUser { Id = "user-c", UserName = "userc@test.com", Name = "User C" };

            var t1 = new DateTime(2026, 12, 6, 10, 0, 0);
            var t2 = new DateTime(2026, 12, 6, 10, 5, 0);
            var t3 = new DateTime(2026, 12, 6, 10, 10, 0);
            var tOther = new DateTime(2026, 12, 6, 10, 2, 0);

            var msg2 = new Message
            {
                Id = 2,
                SenderId = "user-b",
                ReceiverId = "user-a",
                Content = "Reply from B",
                SentTime = t2
            };

            var msg1 = new Message
            {
                Id = 1,
                SenderId = "user-a",
                ReceiverId = "user-b",
                Content = "First message from A",
                SentTime = t1
            };

            var msg3 = new Message
            {
                Id = 3,
                SenderId = "user-a",
                ReceiverId = "user-b",
                Content = "Follow-up from A",
                SentTime = t3
            };

            var unrelatedMsg = new Message
            {
                Id = 4,
                SenderId = "user-a",
                ReceiverId = "user-c",
                Content = "Chat with C",
                SentTime = tOther
            };

            await _context.Users.AddRangeAsync(userA, userB, userC);
            await _context.Messages.AddRangeAsync(msg2, msg1, msg3, unrelatedMsg);
            await _context.SaveChangesAsync();

            var result = (await _repository.GetAllMessagesByChatIdsAsync("user-a", "user-b")).ToList();

            Assert.That(result.Count, Is.EqualTo(3));
            Assert.That(result[0].Content, Is.EqualTo("First message from A"));
            Assert.That(result[1].Content, Is.EqualTo("Reply from B"));
            Assert.That(result[2].Content, Is.EqualTo("Follow-up from A"));

            Assert.That(result[0].Sender, Is.Not.Null);
            Assert.That(result[0].Sender.Id, Is.EqualTo("user-a"));
            Assert.That(result[0].Receiver, Is.Not.Null);
            Assert.That(result[0].Receiver.Id, Is.EqualTo("user-b"));
        }

        [Test]
        public async Task GetAllMessagesByChatIdsAsync_WhenNoMessagesBetweenUsers_ReturnsEmptyCollection()
        {
            var userA = new ApplicationUser { Id = "user-a", UserName = "usera@test.com", Name = "User A" };
            var userB = new ApplicationUser { Id = "user-b", UserName = "userb@test.com", Name = "User B" };

            await _context.Users.AddRangeAsync(userA, userB);
            await _context.SaveChangesAsync();

            var result = await _repository.GetAllMessagesByChatIdsAsync("user-a", "user-b");

            Assert.That(result, Is.Empty);
        }
    }
}