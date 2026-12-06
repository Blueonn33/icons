using icons.Core.Contracts;
using icons.Core.Services;
using icons.Core.ViewModels.Icons;
using icons.Data.Common;
using icons.Data.Enums;
using icons.Data.Models;
using Microsoft.AspNetCore.Identity;
using MockQueryable;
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
                    User = new ApplicationUser
                    {
                        Id = "user-1", Name = "testuser", UserName = "testuser", ProfilePictureUrl = "url"
                    },
                    UserId = "user-1",
                    Username = "testuser",
                    UserProfilePictureUrl = "url"
                },
                new Icon
                {
                    Id = 2,
                    AverageRating = 4.7,
                    Description = "Страхотна икона",
                    ImageUrl =
                        "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Ftse4.mm.bing.net%2Fth%2Fid%2FOIP.2peALFxK6-erVyhKpH0m0gHaHa%3Fr%3D0%26pid%3DApi&f=1&ipt=483998342cf3938eb5e0e19c50618321ec71835b82e11d9197f0514fb8270237&ipo=images",
                    PublishedTime = new DateTime(2026, 7, 7),
                    Reviews = new List<Review>()
                    {
                        new Review()
                        {
                            Id = 1,
                            IconId = 2,
                            Description = "Супер икона",
                            PublishedTime = new DateTime(2026, 11, 11),
                            Rating = EnumReviewRating.VeryGood,
                            User = new ApplicationUser
                            {
                                Id = "user-2", Name = "seconduser", UserName = "seconduser", ProfilePictureUrl = "url"
                            },
                            UserId = "user-2",
                            Title = "Заглавие",
                            Username = "seconduser"
                        }
                    },
                    Sources = new List<Source>()
                    {
                        new Source()
                        {
                            Id = 1,
                            IconId = 2,
                            Name = "Black Clover Wiki",
                            SourceUrl = "https://blackclover.fandom.com/wiki/Noelle_Silva"
                        }
                    },
                    Title = "Noelle Silva",
                    User = new ApplicationUser
                    {
                        Id = "user-2", Name = "seconduser", UserName = "seconduser", ProfilePictureUrl = "url"
                    },
                    UserId = "user-2"
                },
                new Icon
                {
                    Id = 3,
                    AverageRating = 5,
                    Description = "Отлична икона",
                    ImageUrl =
                        "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Ftse3.mm.bing.net%2Fth%2Fid%2FOIP.CWqpTEpbBrj0mQA5pjTXYgHaFC%3Fr%3D0%26pid%3DApi&f=1&ipt=875763583ad0eb3b11754b9d238fbcb744a9095f7cf9cf525444244bbef0db92&ipo=images",
                    PublishedTime = new DateTime(2026, 5, 5),
                    Reviews = new List<Review>(),
                    Sources = new List<Source>(),
                    Title = "Silva",
                    User = new ApplicationUser
                    {
                        Id = "user-3", Name = "testuser1", UserName = "testuser1", ProfilePictureUrl = "url"
                    },
                    UserId = "user-3",
                    Username = "testuser1",
                    UserProfilePictureUrl = "url"
                },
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

        [Test]
        [TestCase(117)]
        public async Task DeleteIconAsync_WhenIconIdIsForNotExistingIcon_ReturnFalseForInvalidId(int id)
        {
            // Arrange
            bool expectedResult = false;
            _mockRepository
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync((Icon?)null);

            // Act
            bool actualResult = await _iconService.DeleteIconAsync(id);

            // Assert
            Assert.That(actualResult, Is.EqualTo(expectedResult));
            _mockRepository.Verify(r => r.GetByIdAsync(It.IsAny<int>()), Times.Once);
            _mockRepository.Verify(r => r.Delete(It.IsAny<Icon>()), Times.Never);
            _mockRepository.Verify(r => r.SaveAsync(), Times.Never);
        }

        [Test]
        public async Task DeleteIconAsync_WhenIconIdIsForExistingIcon_ReturnTrueForSuccessfulDeletion()
        {
            // Arrange
            bool expectedResult = true;
            var icon = CreateSampleIcons().First();

            _mockRepository
                .Setup(r => r.GetByIdAsync(icon.Id))
                .ReturnsAsync(icon);

            // Act
            bool actualResult = await _iconService.DeleteIconAsync(icon.Id);

            // Assert
            Assert.That(actualResult, Is.EqualTo(expectedResult));
            _mockRepository.Verify(r => r.GetByIdAsync(icon.Id), Times.Once);
            _mockRepository.Verify(r => r.Delete(icon), Times.Once);
            _mockRepository.Verify(r => r.SaveAsync(), Times.Once);
        }


        // UpdateIconAsync
        [Test]
        [TestCase(0)]
        [TestCase(-17)]
        public async Task UpdateIconAsync_WhenIconIdIsZeroOrLess_ReturnFalseForInvalidId(int id)
        {
            // Arrange
            bool expectedResult = false;

            var iconUpdateModel = new IconUpdateInputModel()
            {
                Title = "Noelle",
                Description = "Noelle is in Black Bulls",
                ImageUrl = "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Fwallpaperaccess.com%2Ffull%2F2156811.jpg&f=1&nofb=1&ipt=07013b75b00aacbffeeaf195e1a9b83f44b50950a484dd186e8602a6cb30dc5f&ipo=images"
            };

            // Act
            var actualResult = await _iconService.UpdateIconAsync(id, iconUpdateModel);

            // Assert
            Assert.That(actualResult, Is.EqualTo(expectedResult));
            _mockRepository.Verify(r => r.GetByIdAsync(It.IsAny<int>()), Times.Never);
            _mockRepository.Verify(r => r.Update(It.IsAny<Icon>()), Times.Never);
            _mockRepository.Verify(r => r.SaveAsync(), Times.Never);
        }

        [Test]
        [TestCase(1117)]
        public async Task UpdateIconAsync_WhenIconIdIsForNotExistingIcon_ReturnFalseForInvalidId(int id)
        {
            // Arrange
            bool expectedResult = false;

            _mockRepository
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync((Icon?)null);

            var iconUpdateModel = new IconUpdateInputModel()
            {
                Title = "Noelle",
                Description = "Noelle is in Black Bulls",
                ImageUrl = "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Fwallpaperaccess.com%2Ffull%2F2156811.jpg&f=1&nofb=1&ipt=07013b75b00aacbffeeaf195e1a9b83f44b50950a484dd186e8602a6cb30dc5f&ipo=images"
            };

            // Act
            bool actualResult = await _iconService.UpdateIconAsync(id, iconUpdateModel);

            // Assert
            Assert.That(actualResult, Is.EqualTo(expectedResult));
            _mockRepository.Verify(r => r.GetByIdAsync(It.IsAny<int>()), Times.Once);
            _mockRepository.Verify(r => r.Update(It.IsAny<Icon>()), Times.Never);
            _mockRepository.Verify(r => r.SaveAsync(), Times.Never);
        }

        [Test]
        [TestCase(1)]
        public async Task UpdateIconAsync_WhenIconIdIsForExistingIcon_ReturnTrueForSuccessfulUpdate(int id)
        {
            // Arrange
            bool expectedResult = true;
            var icon = CreateSampleIcons().First();

            _mockRepository
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(icon);

            var iconUpdateModel = new IconUpdateInputModel()
            {
                Title = "Noelle",
                Description = "Noelle is in Black Bulls",
                ImageUrl = "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Fwallpaperaccess.com%2Ffull%2F2156811.jpg&f=1&nofb=1&ipt=07013b75b00aacbffeeaf195e1a9b83f44b50950a484dd186e8602a6cb30dc5f&ipo=images"
            };

            // Act
            var actualResult = await _iconService.UpdateIconAsync(id, iconUpdateModel);

            // Assert
            Assert.That(actualResult, Is.EqualTo(expectedResult));
            Assert.That(iconUpdateModel.Title, Is.EqualTo(icon.Title));
            Assert.That(icon.Description, Is.EqualTo(iconUpdateModel.Description));
            Assert.That(icon.ImageUrl, Is.EqualTo(iconUpdateModel.ImageUrl));
            _mockRepository.Verify(r => r.GetByIdAsync(icon.Id), Times.Once);
            _mockRepository.Verify(r => r.Update(icon), Times.Once);
            _mockRepository.Verify(r => r.SaveAsync(), Times.Once);
        }


        // AddIconAsync
        [Test]
        public void AddIconAsync_WhenUserIdIsForNotExistingUser_ThrowException()
        {
            // Arrange
            var expectedResult = "Потребителят не е открит";
            var iconModel = new IconInputModel()
            {
                Title = "Noelle",
                Description = "Noelle is in Black Bulls",
                ImageUrl = "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Fwallpaperaccess.com%2Ffull%2F2156811.jpg&f=1&nofb=1&ipt=07013b75b00aacbffeeaf195e1a9b83f44b50950a484dd186e8602a6cb30dc5f&ipo=images",
                Id = 1,
                UserId = "user-1"
            };

            _mockUserManager
                .Setup(u => u.FindByIdAsync(iconModel.UserId))
                .ReturnsAsync((ApplicationUser?)null);

            // Act & Assert
            var ex = Assert.ThrowsAsync<KeyNotFoundException>(async () => await _iconService.AddIconAsync(iconModel));
            Assert.That(ex.Message, Is.EqualTo(expectedResult));
            _mockUserManager.Verify(u => u.FindByIdAsync(It.IsAny<string>()), Times.Once);
            _mockUserService.Verify(s => s.UpdateRankAsync(It.IsAny<ApplicationUser>()), Times.Never);
            _mockRepository.Verify(r => r.AddAsync(It.IsAny<Icon>()), Times.Never);
            _mockRepository.Verify(r => r.SaveAsync(), Times.Never);
        }

        [Test]
        public async Task AddIconAsync_WhenUserIdIsForExistingUser_AddIconAndUpdateElixir()
        {
            // Arrange
            var icon = CreateSampleIcons().First();
            var user = new ApplicationUser { Id = "user-1", Name = "TestUser", ProfilePictureUrl = "url", Elixir = 10 };
            var expectedElixir = user.Elixir + 20;

            _mockUserManager
                .Setup(u => u.FindByIdAsync(user.Id))
                .ReturnsAsync(user);

            var iconModel = new IconInputModel()
            {
                Title = icon.Title,
                Description = icon.Description,
                Id = icon.Id,
                ImageUrl = icon.ImageUrl,
                UserId = user.Id
            };

            // Act

            await _iconService.AddIconAsync(iconModel);
            var actualElixir = user.Elixir;

            // Assert
            Assert.That(actualElixir, Is.EqualTo(expectedElixir));
            _mockRepository.Verify(r => r.AddAsync(It.IsAny<Icon>()), Times.Once);
            _mockRepository.Verify(r => r.SaveAsync(), Times.Once);
            _mockUserManager.Verify(u => u.FindByIdAsync(user.Id), Times.Once);
            _mockUserService.Verify(s => s.UpdateRankAsync(user), Times.Once);
        }


        // GetIconByIdAsync
        [Test]
        [TestCase(0)]
        [TestCase(-1717)]
        public async Task GetIconByIdAsync_WhenIconIdIsZeroOrLess_ReturnNullForInvalidId(int id)
        {
            // Act
            var icon = await _iconService.GetIconByIdAsync(id);

            // Assert
            Assert.That(icon, Is.EqualTo(null));
            _mockRepository.Verify(r => r.GetIconWithSourcesAndReviewsByIdAsync(It.IsAny<int>()), Times.Never);
            _mockUserManager.Verify(u => u.FindByIdAsync(It.IsAny<string>()), Times.Never);
        }

        [Test]
        [TestCase(17)]
        public async Task GetIconByIdAsync_WhenIconDoesNotExist_ReturnsNull(int id)
        {
            // Arrange
            _mockRepository
                .Setup(r => r.GetIconWithSourcesAndReviewsByIdAsync(id))
                .ReturnsAsync((Icon?)null);

            // Act
            var icon = await _iconService.GetIconByIdAsync(id);

            // Assert
            Assert.That(icon, Is.EqualTo(null));
            _mockRepository.Verify(r => r.GetIconWithSourcesAndReviewsByIdAsync(It.IsAny<int>()), Times.Once);
            _mockUserManager.Verify(u => u.FindByIdAsync(It.IsAny<string>()), Times.Never);
        }

        [Test]
        public async Task GetIconByIdAsync_WhenIconExistButUserIdIsInvalid_ReturnsNull()
        {
            // Arrange
            var icon = CreateSampleIcons().First();

            _mockRepository
                .Setup(r => r.GetIconWithSourcesAndReviewsByIdAsync(icon.Id))
                .ReturnsAsync(icon);

            _mockUserManager
                .Setup(u => u.FindByIdAsync(icon.UserId))
                .ReturnsAsync((ApplicationUser?)null);

            // Act
            var result = await _iconService.GetIconByIdAsync(icon.Id);

            // Assert
            Assert.That(result, Is.Null);
            _mockRepository.Verify(r => r.GetIconWithSourcesAndReviewsByIdAsync(icon.Id), Times.Once);
            _mockUserManager.Verify(u => u.FindByIdAsync(icon.UserId), Times.Once);
        }

        [Test]
        public async Task GetIconByIdAsync_WhenIconExistButHasNoReviews_ReturnsZeroForAverageRating()
        {
            // Arrange
            var icon = CreateSampleIcons().First();
            icon.Reviews = new List<Review>();
            icon.Sources = new List<Source>();

            var user = new ApplicationUser
            {
                Id = icon.UserId,
                Name = "test-user",
                ProfilePictureUrl = "url"
            };

            _mockRepository
                .Setup(r => r.GetIconWithSourcesAndReviewsByIdAsync(icon.Id))
                .ReturnsAsync(icon);

            _mockUserManager
                .Setup(u => u.FindByIdAsync(icon.UserId))
                .ReturnsAsync(user);

            _mockUserService
                .Setup(s => s.GetRankImage(user.Rank))
                .Returns("rank.png");

            // Act
            var result = await _iconService.GetIconByIdAsync(icon.Id);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(icon.Id));
            Assert.That(result.Title, Is.EqualTo(icon.Title));
            Assert.That(result.Username, Is.EqualTo(user.Name));
            Assert.That(result.AverageRating, Is.EqualTo(0));
            Assert.That(result.Reviews.Reviews, Is.Empty);
            _mockRepository.Verify(r => r.GetIconWithSourcesAndReviewsByIdAsync(icon.Id), Times.Once);
            _mockUserManager.Verify(u => u.FindByIdAsync(icon.UserId), Times.Once);
        }

        [Test]
        public async Task GetIconByIdAsync_WhenIconExists_ReturnsIconData()
        {
            // Arrange
            var icon = CreateSampleIcons()[1];
            icon.Sources = new List<Source>();

            var user = new ApplicationUser
            {
                Id = icon.UserId,
                Name = "test-user",
                ProfilePictureUrl = "url"
            };

            _mockRepository
                .Setup(r => r.GetIconWithSourcesAndReviewsByIdAsync(icon.Id))
                .ReturnsAsync(icon);

            _mockUserManager
                .Setup(u => u.FindByIdAsync(icon.UserId))
                .ReturnsAsync(user);

            _mockUserService
                .Setup(s => s.GetRankImage(user.Rank))
                .Returns("rank.png");

            // Act
            var result = await _iconService.GetIconByIdAsync(icon.Id);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(icon.Id));
            Assert.That(result.Title, Is.EqualTo(icon.Title));
            Assert.That(result.Username, Is.EqualTo(user.Name));
            Assert.That(result.AverageRating, Is.EqualTo(4));
            Assert.That(result.Reviews.Reviews, Is.Not.Empty);
            _mockRepository.Verify(r => r.GetIconWithSourcesAndReviewsByIdAsync(icon.Id), Times.Once);
            _mockUserManager.Verify(u => u.FindByIdAsync(icon.UserId), Times.Once);
        }

        [Test]
        public async Task GetIconByIdAsync_WhenIconHasSources_MapsSourcesCorrectly()
        {
            // Arrange
            var icon = CreateSampleIcons()[1];
            var expectedSource = icon.Sources.First();

            var user = new ApplicationUser
            {
                Id = icon.UserId,
                Name = "test-user",
                ProfilePictureUrl = "url"
            };

            _mockRepository
                .Setup(r => r.GetIconWithSourcesAndReviewsByIdAsync(icon.Id))
                .ReturnsAsync(icon);

            _mockUserManager
                .Setup(u => u.FindByIdAsync(icon.UserId))
                .ReturnsAsync(user);

            _mockUserService
                .Setup(s => s.GetRankImage(user.Rank))
                .Returns("rank.png");

            // Act
            var result = await _iconService.GetIconByIdAsync(icon.Id);

            // Assert
            Assert.That(result, Is.Not.Null);
            var sources = result!.Sources.Sources.ToList();
            Assert.That(sources, Has.Count.EqualTo(1));
            Assert.That(sources[0].Name, Is.EqualTo(expectedSource.Name));
            Assert.That(sources[0].SourceUrl, Is.EqualTo(expectedSource.SourceUrl));
            _mockRepository.Verify(r => r.GetIconWithSourcesAndReviewsByIdAsync(icon.Id), Times.Once);
            _mockUserManager.Verify(u => u.FindByIdAsync(icon.UserId), Times.Once);
        }


        // GetTop3IconsAsync
        [Test]
        public async Task GetTop3IconsAsync_WhenThereAreNoIcons_ReturnsEmptyList()
        {
            // Arrange
            _mockRepository
                .Setup(r => r.GetTop3IconsAsync())
                .ReturnsAsync(new List<Icon>());

            // Act
            var icons = await _iconService.GetTop3IconsAsync();

            // Assert
            Assert.That(icons, Is.Not.Null);
            Assert.That(icons.Top3Icons, Is.Empty);
            _mockRepository.Verify(r => r.GetTop3IconsAsync(), Times.Once);
        }

        [Test]
        public async Task GetTop3IconsAsync_WhenIconsExist_ReturnsMappedIcons()
        {
            // Arrange
            var sampleIcons = CreateSampleIcons();

            _mockRepository
                .Setup(r => r.GetTop3IconsAsync())
                .ReturnsAsync(sampleIcons);

            // Act
            var model = await _iconService.GetTop3IconsAsync();

            // Assert
            Assert.That(model, Is.Not.Null);
            Assert.That(model.Top3Icons, Is.Not.Empty);
            Assert.That(model.Top3Icons.Count(), Is.EqualTo(sampleIcons.Count));

            var firstActual = model.Top3Icons.First();
            var firstExpected = sampleIcons.First();
            Assert.That(firstActual.Id, Is.EqualTo(firstExpected.Id));
            Assert.That(firstActual.Title, Is.EqualTo(firstExpected.Title));
            Assert.That(firstActual.Username, Is.EqualTo(firstExpected.User.Name));
            Assert.That(firstActual.UserId, Is.EqualTo(firstExpected.User.Id));

            _mockRepository.Verify(r => r.GetTop3IconsAsync(), Times.Once);
        }


        // GetAllIconsByUserIdAsync
        [Test]
        public async Task GetAllIconsByUserIdAsync_WhenUserDoesNotExist_ThrowsKeyNotFoundException()
        {
            // Arrange
            var user = new ApplicationUser
            {
                Id = "user-3",
                Name = "testuser1",
                UserName = "testuser1",
                ProfilePictureUrl = "url"
            };

            var expectedMessage = "Потребителят не е открит";

            _mockUserManager
                .Setup(r => r.FindByIdAsync(user.Id))
                .ReturnsAsync((ApplicationUser?)null);

            // Act & Assert
            var ex = Assert.ThrowsAsync<KeyNotFoundException>(async () => await _iconService.GetAllIconsByUserIdAsync(user.Id));
            Assert.That(ex.Message, Is.EqualTo(expectedMessage));
            _mockRepository.Verify(r => r.GetAllIconsByUserIdAsync(user.Id), Times.Never);
        }

        [Test]
        public async Task GetAllIconsByUserIdAsync_WhenUserExistsButHasNoIcons_ReturnsEmptyList()
        {
            // Arrange
            var user = new ApplicationUser
            {
                Id = "user-3",
                Name = "testuser1",
                UserName = "testuser1",
                ProfilePictureUrl = "url",
                Icons = new List<Icon>()
            };

            _mockRepository
                .Setup(r => r.GetAllIconsByUserIdAsync(user.Id))
                .ReturnsAsync(new List<Icon>());

            _mockUserManager
                .Setup(r => r.FindByIdAsync(user.Id))
                .ReturnsAsync(user);

            // Act
            var icons = await _iconService.GetAllIconsByUserIdAsync(user.Id);

            // Assert
            Assert.That(icons, Is.Empty);
            _mockRepository.Verify(r => r.GetAllIconsByUserIdAsync(user.Id), Times.Once);
        }

        [Test]
        public async Task GetAllIconsByUserIdAsync_WhenUserExistsAndHasIcons_ReturnsIcons()
        {
            // Arrange
            var user = new ApplicationUser
            {
                Id = "user-3",
                Name = "testuser1",
                UserName = "testuser1",
                ProfilePictureUrl = "url",
                Icons = CreateSampleIcons()
            };

            _mockRepository
                .Setup(r => r.GetAllIconsByUserIdAsync(user.Id))
                .ReturnsAsync(user.Icons);

            _mockUserManager
                .Setup(r => r.FindByIdAsync(user.Id))
                .ReturnsAsync(user);

            // Act
            var icons = await _iconService.GetAllIconsByUserIdAsync(user.Id);

            // Assert
            Assert.That(icons.Count(), Is.EqualTo(user.Icons.Count));
            _mockRepository.Verify(r => r.GetAllIconsByUserIdAsync(user.Id), Times.Once);

            var actualFirst = icons.First();
            var expectedFirst = user.Icons.First();

            Assert.That(actualFirst.Id, Is.EqualTo(expectedFirst.Id));
            Assert.That(actualFirst.Title, Is.EqualTo(expectedFirst.Title));
            Assert.That(actualFirst.ImageUrl, Is.EqualTo(expectedFirst.ImageUrl));
            Assert.That(actualFirst.UserId, Is.EqualTo(expectedFirst.UserId));
        }


        // GetAllIconsSortedAsync
        [Test]
        public async Task GetAllIconsSortedAsync_WhenThereAreNoIcons_ReturnsEmptyList()
        {
            // Arrange
            var mockQueryable = new List<Icon>().BuildMock();
            var sort = EnumIconSortOptions.DateAsc;
            var searchTerm = string.Empty;

            _mockRepository
                .Setup(r => r.GetAllIconsSortedQuery(sort, searchTerm))
                .Returns(mockQueryable);

            // Act
            var icons = await _iconService.GetAllIconsSortedAsync(sort, 1, 1, searchTerm);

            // Assert
            Assert.That(icons, Is.Not.Null);
            Assert.That(icons.GetAllIcons, Is.Empty);
            Assert.That(icons.Sort, Is.EqualTo(sort));
            Assert.That(icons.SearchTerm, Is.EqualTo(searchTerm));
            _mockRepository.Verify(r => r.GetAllIconsSortedQuery(sort, searchTerm), Times.Once);
        }

        [Test]
        public async Task GetAllIconsSortedAsync_WhenThereAreIconsButNoSearchTerm_ReturnsAllMappedIcons()
        {
            // Arrange
            var sampleIcons = CreateSampleIcons();
            var mockQueryable = sampleIcons.BuildMock();
            var sort = EnumIconSortOptions.DateAsc;

            _mockRepository
                .Setup(r => r.GetAllIconsSortedQuery(sort, null))
                    .Returns(mockQueryable);

            // Act
            var icons = await _iconService.GetAllIconsSortedAsync(sort, 1, 10, null);

            // Assert
            Assert.That(icons, Is.Not.Null);
            Assert.That(icons.GetAllIcons.Count, Is.EqualTo(sampleIcons.Count));
            Assert.That(icons.Sort, Is.EqualTo(sort));
            Assert.That(icons.SearchTerm, Is.Null);
            _mockRepository.Verify(r => r.GetAllIconsSortedQuery(sort, null), Times.Once);
        }

        [Test]
        public async Task GetAllIconsSortedAsync_WhenThereAreIconsAndSearchTerm_ReturnsAllMappedIcons()
        {
            // Arrange
            var sampleIcons = CreateSampleIcons();
            var mockQueryable = sampleIcons.BuildMock();
            var sort = EnumIconSortOptions.DateAsc;
            var searchTerm = "Silva";

            _mockRepository
                .Setup(r => r.GetAllIconsSortedQuery(sort, searchTerm))
                .Returns(mockQueryable);

            // Act
            var icons = await _iconService.GetAllIconsSortedAsync(sort, 1, 10, searchTerm);

            // Assert
            Assert.That(icons, Is.Not.Null);
            Assert.That(icons.GetAllIcons.Count, Is.EqualTo(sampleIcons.Count));
            Assert.That(icons.Sort, Is.EqualTo(sort));
            Assert.That(icons.SearchTerm, Is.EqualTo(searchTerm));
            _mockRepository.Verify(r => r.GetAllIconsSortedQuery(sort, searchTerm), Times.Once);
        }
    }
}