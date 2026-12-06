using icons.Core.Services.Email;

namespace icons.Tests.Services
{
    [TestFixture]
    public class EmailSenderTests
    {
        private EmailSender _emailSender;

        [SetUp]
        public void SetUp()
        {
            _emailSender = new EmailSender();
        }

        [Test]
        public async Task SendEmailAsync_WhenCalled_WritesExpectedOutputAndReturnsCompletedTask()
        {
            var originalOut = Console.Out;
            using var writer = new StringWriter();
            Console.SetOut(writer);

            try
            {
                var task = _emailSender.SendEmailAsync("user@example.com", "Test Subject", "<p>Body</p>");
                await task;

                Assert.That(task.IsCompletedSuccessfully, Is.True);
                Assert.That(writer.ToString().Trim(), Is.EqualTo("Email to user@example.com: Test Subject"));
            }
            finally
            {
                Console.SetOut(originalOut);
            }
        }
    }
}