using icons.Core.Contracts;
using icons.Core.Services;
using icons.Data.Common;
using icons.Data.Models;
using Microsoft.AspNetCore.Identity;
using Moq;

namespace icons.Tests.Services
{
    [TestFixture]
    public class IconServiceTests
    {
        private Mock<IIconRepository> _mockRepository;
        private IconService _iconService;
        private Mock<IUserService> _mockUserService;
        private Mock<UserManager<ApplicationUser>> _mockUserManager;

        [SetUp]
        public void SetUp()
        {
            _mockRepository = new Mock<IIconRepository>();
            _mockUserService = new Mock<IUserService>();
            var userStoreMock = new Mock<IUserStore<ApplicationUser>>();
            _mockUserManager = new Mock<UserManager<ApplicationUser>>(
                userStoreMock.Object, null!, null!, null!, null!, null!, null!, null!, null!);

            _iconService = new IconService(_mockRepository.Object, _mockUserService.Object, _mockUserManager.Object);
        }

        private List<Icon> CreateSampleIcons()
        {
            return
            [
                new Icon
                {
                    Id = 1,
                    AverageRating = 4.6,
                    Description = "Много добра икона",
                    ImageUrl =
                        "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Ftse3.mm.bing.net%2Fth%2Fid%2FOIP.CWqpTEpbBrj0mQA5pjTXYgHaFC%3Fr%3D0%26pid%3DApi&f=1&ipt=875763583ad0eb3b11754b9d238fbcb744a9095f7cf9cf525444244bbef0db92&ipo=images",
                    PublishedTime = new DateTime(2026, 5, 15),
                    Reviews = new List<Review>(),
                    Sources = new List<Source>(),
                    Title = "Nozel Silva",
                    User = new ApplicationUser { Id = "user-1", UserName = "testuser" },
                    UserId = "user-1"
                },

                new Icon
                {
                    Id = 2,
                    AverageRating = 4.7,
                    Description = "Страхотна икона",
                    ImageUrl =
                        "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Ftse4.mm.bing.net%2Fth%2Fid%2FOIP.2peALFxK6-erVyhKpH0m0gHaHa%3Fr%3D0%26pid%3DApi&f=1&ipt=483998342cf3938eb5e0e19c50618321ec71835b82e11d9197f0514fb8270237&ipo=images",
                    PublishedTime = new DateTime(2026, 7, 7),
                    Reviews = new List<Review>(),
                    Sources = new List<Source>(),
                    Title = "Noelle Silva",
                    User = new ApplicationUser { Id = "user-2", UserName = "seconduser" },
                    UserId = "user-2"
                }
            ];
        }

        // GetIconsCount
        [Test]
        public async Task GetIconsCountAsync_WhenIconsExist_ReturnCorrectCount()
        {
            // Arrange
            int expectedCount = 11;
            _mockRepository
                .Setup(r => r.GetIconsCountAsync())
                .ReturnsAsync(expectedCount);

            // Act
            int actualCount = await _iconService.GetIconsCountAsync();

            // Assert
            Assert.That(actualCount, Is.EqualTo(expectedCount));
            _mockRepository.Verify(r => r.GetIconsCountAsync(), Times.Once);
        }


        [Test]
        public async Task GetIconsCountAsync_WhenIconsDoNotExist_ReturnZeroCount()
        {
            // Arrange
            int expectedCount = 0;
            _mockRepository
                .Setup(r => r.GetIconsCountAsync())
                .ReturnsAsync(expectedCount);

            // Act
            int actualCount = await _iconService.GetIconsCountAsync();

            // Assert
            Assert.That(actualCount, Is.EqualTo(expectedCount));
            _mockRepository.Verify(r => r.GetIconsCountAsync(), Times.Once);
        }

        // DeleteIconAsync
        [Test]
        [TestCase(0)]
        [TestCase(-1)]
        public async Task DeleteIconAsync_WhenIconIdIsZeroOrLess_ReturnFalseForInvalidId(int id)
        {
            // Arrange
            bool expectedResult = false;

            // Act
            var actualResult = await _iconService.DeleteIconAsync(id);

            // Assert
            Assert.That(actualResult, Is.EqualTo(expectedResult));
            _mockRepository.Verify(r => r.GetByIdAsync(It.IsAny<int>()), Times.Never);
        }
    }
}
