using icons.Data.Models;

namespace icons.Tests.Models
{
    [TestFixture]
    public class SourceTests
    {
        [Test]
        public void Source_SetAndGetProperties_AssignsAllValuesCorrectly()
        {
            // Arrange
            var icon = new Icon { Id = 5, Title = "Sample Icon" };

            // Act
            var source = new Source
            {
                Id = 12,
                Name = "Official Wiki",
                SourceUrl = "https://example.com/wiki",
                UserId = "user-123",
                IconId = icon.Id,
                Icon = icon
            };

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(source.Id, Is.EqualTo(12));
                Assert.That(source.Name, Is.EqualTo("Official Wiki"));
                Assert.That(source.SourceUrl, Is.EqualTo("https://example.com/wiki"));
                Assert.That(source.UserId, Is.EqualTo("user-123"));
                Assert.That(source.IconId, Is.EqualTo(5));
                Assert.That(source.Icon, Is.SameAs(icon));
            });
        }
    }
}
