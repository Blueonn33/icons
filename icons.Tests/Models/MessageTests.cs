using icons.Data.Models;

namespace icons.Tests.Models
{
    [TestFixture]
    public class MessageTests
    {
        [Test]
        public void Message_SetAndGetProperties_AssignsAllValuesCorrectly()
        {
            // Arrange
            var sentTime = new DateTime(2026, 12, 6, 15, 0, 0);
            var sender = new ApplicationUser { Id = "sender-1", Name = "Sender" };
            var receiver = new ApplicationUser { Id = "receiver-1", Name = "Receiver" };

            // Act
            var message = new Message
            {
                Id = 42,
                Content = "Hello there",
                SentTime = sentTime,
                SenderId = sender.Id,
                Sender = sender,
                ReceiverId = receiver.Id,
                Receiver = receiver
            };

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(message.Id, Is.EqualTo(42));
                Assert.That(message.Content, Is.EqualTo("Hello there"));
                Assert.That(message.SentTime, Is.EqualTo(sentTime));
                Assert.That(message.SenderId, Is.EqualTo("sender-1"));
                Assert.That(message.Sender, Is.SameAs(sender));
                Assert.That(message.ReceiverId, Is.EqualTo("receiver-1"));
                Assert.That(message.Receiver, Is.SameAs(receiver));
            });
        }
    }
}
