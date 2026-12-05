using AutoMapper;
using icons.Core.Contracts;
using icons.Core.Mappings;
using icons.Core.Services;
using icons.Core.ViewModels.Reviews;
using icons.Data.Common;
using icons.Data.Enums;
using icons.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace icons.Tests.Services
{
    [TestFixture]
    public class ReviewServiceTests
    {
        private Mock<IReviewRepository> _reviewRepository;
        private Mock<IIconRepository> _iconRepository;
        private ReviewService _reviewService;
        private Mock<IUserService> _mockUserService;
        private Mock<UserManager<ApplicationUser>> _mockUserManager;
        private IMapper _mapper;

        [SetUp]
        public void SetUp()
        {
            _reviewRepository = new Mock<IReviewRepository>();
            _iconRepository = new Mock<IIconRepository>();

            _mockUserService = new Mock<IUserService>();
            var userStoreMock = new Mock<IUserStore<ApplicationUser>>();
            _mockUserManager = new Mock<UserManager<ApplicationUser>>(
                userStoreMock.Object, null!, null!, null!, null!, null!, null!, null!, null!);

            var mapperConfig = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<LeaderboardProfile>();
            }, NullLoggerFactory.Instance);

            _mapper = mapperConfig.CreateMapper();

            _reviewService = new ReviewService(
                _reviewRepository.Object,
                _iconRepository.Object,
                _mockUserService.Object,
                _mockUserManager.Object,
                _mapper);
        }

        private ApplicationUser SeedUser(string id = "user-1")
        {
            return new ApplicationUser
            {
                Id = id,
                Name = "Nozel Silva",
                UserName = "nozel@test.com",
                ProfilePictureUrl = "url1",
                Elixir = 2700,
                Rank = EnumUserElixirRank.Titan,
                IsDeleted = false
            };
        }

        private List<Review> SeedReviews(ApplicationUser user)
        {
            return new List<Review>
            {
                new Review
                {
                    Id = 1,
                    IconId = 1,
                    Title = "Страхотен герой",
                    Description = "Много добре развит персонаж.",
                    Rating = EnumReviewRating.Excellent,
                    PublishedTime = new DateTime(2026, 5, 11),
                    UserId = user.Id,
                    User = user,
                    Username = user.Name,
                    UserProfilePictureUrl = user.ProfilePictureUrl!
                },
                new Review
                {
                    Id = 2,
                    IconId = 1,
                    Title = "Добро впечатление",
                    Description = "Харесва ми историята.",
                    Rating = EnumReviewRating.Good,
                    PublishedTime = new DateTime(2026, 6, 12),
                    UserId = user.Id,
                    User = user,
                    Username = user.Name,
                    UserProfilePictureUrl = user.ProfilePictureUrl!
                }
            };
        }

        private Icon SeedIcon(ApplicationUser user, List<Review>? reviews = null)
        {
            return new Icon
            {
                Id = 1,
                Title = "Nozel Silva",
                Description = "Описание 1",
                ImageUrl = "img1",
                AverageRating = 4.5,
                PublishedTime = new DateTime(2026, 5, 10),
                UserId = user.Id,
                User = user,
                Username = user.Name,
                UserProfilePictureUrl = user.ProfilePictureUrl!,
                Reviews = reviews ?? new List<Review>()
            };
        }

        private ReviewInputModel SeedReviewInputModel(string userId = "user-1", int iconId = 1)
        {
            return new ReviewInputModel
            {
                Title = "Нов отзив",
                Description = "Много добро представяне и развитие в историята.",
                Rating = EnumReviewRating.VeryGood,
                IconId = iconId,
                UserId = userId,
                Username = "Nozel Silva",
                UserProfilePictureUrl = "url1"
            };
        }

        // AddReviewAsync
        [Test]
        public async Task AddReviewAsync_WhenUserIdIsInvalid_ThrowsException()
        {
            // Arrange
            _mockUserManager
                .Setup(m => m.FindByIdAsync(It.IsAny<string>()))
                .ReturnsAsync((ApplicationUser?)null);

            var inputModel = SeedReviewInputModel();

            // Act & Assert
            Assert.ThrowsAsync<KeyNotFoundException>(async () => await _reviewService.AddReviewAsync(inputModel));
            _reviewRepository.Verify(r => r.AddAsync(It.IsAny<Review>()), Times.Never);
            _iconRepository.Verify(r => r.SaveAsync(), Times.Never);
        }

        [Test]
        public async Task AddReviewAsync_WhenUserIdIsValid_CreatesNewReviewAndUpdatesIconAndUser()
        {
            // Arrange
            var user = SeedUser();
            var reviews = SeedReviews(user);
            var icon = SeedIcon(user, reviews);
            var expectedAverageRating = reviews.Average(r => (int)r.Rating!);

            _mockUserManager
                .Setup(m => m.FindByIdAsync(user.Id))
                .ReturnsAsync(user);

            _iconRepository
                .Setup(i => i.GetIconWithReviewsByIdAsync(icon.Id))
                .ReturnsAsync(icon);

            var inputModel = SeedReviewInputModel();

            // Act
            await _reviewService.AddReviewAsync(inputModel);

            // Assert
            _reviewRepository.Verify(r => r.AddAsync(It.Is<Review>(rev =>
                rev.Title == inputModel.Title &&
                rev.Description == inputModel.Description &&
                rev.Rating == inputModel.Rating &&
                rev.IconId == inputModel.IconId &&
                rev.UserId == inputModel.UserId &&
                rev.Username == inputModel.Username &&
                rev.UserProfilePictureUrl == inputModel.UserProfilePictureUrl)), Times.Once);

            _reviewRepository.Verify(r => r.SaveAsync(), Times.Once);
            _iconRepository.Verify(i => i.SaveAsync(), Times.Once);

            Assert.That(icon.AverageRating, Is.EqualTo(expectedAverageRating));
            Assert.That(user.Elixir, Is.EqualTo(2705));
            _mockUserService.Verify(u => u.UpdateRankAsync(user), Times.Once);
        }

        [Test]
        public async Task AddReviewAsync_WhenIconHasNoReviews_SetsAverageRatingToZero()
        {
            // Arrange
            var user = SeedUser();
            var icon = SeedIcon(user, new List<Review>());

            _mockUserManager
                .Setup(m => m.FindByIdAsync(user.Id))
                .ReturnsAsync(user);

            _iconRepository
                .Setup(i => i.GetIconWithReviewsByIdAsync(icon.Id))
                .ReturnsAsync(icon);

            var inputModel = SeedReviewInputModel();

            // Act
            await _reviewService.AddReviewAsync(inputModel);

            // Assert
            Assert.That(icon.AverageRating, Is.EqualTo(0));
            _iconRepository.Verify(i => i.SaveAsync(), Times.Once);
        }

        // DeleteReviewAsync
        // GetAllReviewsByIconIdSortedAsync
        // GetAllReviewsByUserIdAsync
        // GetReviewByIdAsync
        // UpdateReviewAsync
    }
}
