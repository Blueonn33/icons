using icons.Core.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Moq;

namespace icons.Tests.Services
{
    [TestFixture]
    public class CloudinaryServiceTests
    {
        private Mock<IConfiguration> _mockConfig;
        private CloudinaryService _service;

        [SetUp]
        public void SetUp()
        {
            _mockConfig = new Mock<IConfiguration>();
            _mockConfig.Setup(c => c["Cloudinary:CloudName"]).Returns("test-cloud");
            _mockConfig.Setup(c => c["Cloudinary:ApiKey"]).Returns("test-key");
            _mockConfig.Setup(c => c["Cloudinary:ApiSecret"]).Returns("test-secret");

            _service = new CloudinaryService(_mockConfig.Object);
        }

        [Test]
        public void Constructor_WithValidConfiguration_CreatesServiceInstance()
        {
            Assert.That(_service, Is.Not.Null);
            _mockConfig.Verify(c => c["Cloudinary:CloudName"], Times.Once);
            _mockConfig.Verify(c => c["Cloudinary:ApiKey"], Times.Once);
            _mockConfig.Verify(c => c["Cloudinary:ApiSecret"], Times.Once);
        }

        [Test]
        public void Constructor_WhenCloudNameIsMissing_ThrowsArgumentException()
        {
            var invalidConfig = new Mock<IConfiguration>();
            invalidConfig.Setup(c => c["Cloudinary:CloudName"]).Returns((string?)null);
            invalidConfig.Setup(c => c["Cloudinary:ApiKey"]).Returns("test-key");
            invalidConfig.Setup(c => c["Cloudinary:ApiSecret"]).Returns("test-secret");

            Assert.Throws<ArgumentException>(() => new CloudinaryService(invalidConfig.Object));
        }

        [Test]
        public async Task UploadImageAsync_WhenFileIsNull_ThrowsNullReferenceException()
        {
            Assert.ThrowsAsync<NullReferenceException>(async () =>
                await _service.UploadImageAsync(null!, "icons"));
        }

        [Test]
        public async Task UploadImageAsync_WithFakeCredentials_ThrowsExceptionWhenCallingCloudinary()
        {
            var content = new byte[] { 1, 2, 3, 4 };
            var stream = new MemoryStream(content);
            var formFile = new FormFile(stream, 0, content.Length, "ImageFile", "avatar.png");

            Assert.ThrowsAsync<NullReferenceException>(async () =>
                await _service.UploadImageAsync(formFile, "icons"));
        }
    }
}