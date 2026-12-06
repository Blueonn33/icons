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
                cfg.AddProfile<ReviewProfile>();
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
        [TestCase(0)]
        [TestCase(-1)]
        public async Task DeleteReviewAsync_WhenIdIsInvalid_ReturnsFalse(int invalidId)
        {
            // Act
            var result = await _reviewService.DeleteReviewAsync(invalidId);

            // Assert
            Assert.That(result, Is.False);
            _reviewRepository.Verify(r => r.GetByIdAsync(It.IsAny<int>()), Times.Never);
            _reviewRepository.Verify(r => r.Delete(It.IsAny<Review>()), Times.Never);
        }

        [Test]
        public async Task DeleteReviewAsync_WhenIdIsValidAndIconStillHasReviews_DeletesReviewAndRecalculatesRating()
        {
            // Arrange
            var user = SeedUser();
            var reviews = SeedReviews(user);
            var reviewToDelete = reviews.First();
            var remainingReviews = new List<Review> { reviews.Last() };
            var icon = SeedIcon(user, remainingReviews);
            var expectedAverage = remainingReviews.Average(r => (int)r.Rating!);

            _reviewRepository
                .Setup(r => r.GetByIdAsync(reviewToDelete.Id))
                .ReturnsAsync(reviewToDelete);

            _iconRepository
                .Setup(i => i.GetIconWithReviewsByIdAsync(reviewToDelete.IconId))
                .ReturnsAsync(icon);

            // Act
            var result = await _reviewService.DeleteReviewAsync(reviewToDelete.Id);

            // Assert
            Assert.That(result, Is.True);
            _reviewRepository.Verify(r => r.Delete(reviewToDelete), Times.Once);
            _reviewRepository.Verify(r => r.SaveAsync(), Times.Once);
            _iconRepository.Verify(i => i.SaveAsync(), Times.Once);
            Assert.That(icon.AverageRating, Is.EqualTo(expectedAverage));
        }

        [Test]
        public async Task DeleteReviewAsync_WhenLastReviewIsDeleted_SetsAverageRatingToZero()
        {
            // Arrange
            var user = SeedUser();
            var reviewToDelete = SeedReviews(user).First();
            var icon = SeedIcon(user, new List<Review>());

            _reviewRepository
                .Setup(r => r.GetByIdAsync(reviewToDelete.Id))
                .ReturnsAsync(reviewToDelete);

            _iconRepository
                .Setup(i => i.GetIconWithReviewsByIdAsync(reviewToDelete.IconId))
                .ReturnsAsync(icon);

            // Act
            var result = await _reviewService.DeleteReviewAsync(reviewToDelete.Id);

            // Assert
            Assert.That(result, Is.True);
            Assert.That(icon.AverageRating, Is.EqualTo(0));
            _iconRepository.Verify(i => i.SaveAsync(), Times.Once);
        }


        // GetAllReviewsByIconIdSortedAsync
        [Test]
        public void GetAllReviewsByIconIdSortedAsync_WhenIconDoesNotExist_ThrowsKeyNotFoundException()
        {
            // Arrange
            int invalidIconId = 999;
            _iconRepository
                .Setup(i => i.GetByIdAsync(invalidIconId))
                .ReturnsAsync((Icon?)null);

            // Act & Assert
            Assert.ThrowsAsync<KeyNotFoundException>(async () =>
                await _reviewService.GetAllReviewsByIconIdSortedAsync(invalidIconId, EnumReviewSortOptions.DateDesc));

            _reviewRepository.Verify(r => r.GetAllReviewsByIconIdSortedAsync(It.IsAny<int>(), It.IsAny<EnumReviewSortOptions>()), Times.Never);
        }

        [Test]
        public async Task GetAllReviewsByIconIdSortedAsync_WhenIconExists_ReturnsMappedReviewViewModels()
        {
            // Arrange
            var user = SeedUser();
            var icon = SeedIcon(user);
            var reviews = SeedReviews(user);
            var sortOption = EnumReviewSortOptions.RatingDesc;
            string expectedRankImg = "titan-rank.png";

            _iconRepository
                .Setup(i => i.GetByIdAsync(icon.Id))
                .ReturnsAsync(icon);

            _reviewRepository
                .Setup(r => r.GetAllReviewsByIconIdSortedAsync(icon.Id, sortOption))
                .ReturnsAsync(reviews);

            _mockUserService
                .Setup(u => u.GetRankImage(user.Rank))
                .Returns(expectedRankImg);

            // Act
            var result = (await _reviewService.GetAllReviewsByIconIdSortedAsync(icon.Id, sortOption)).ToList();

            // Assert
            Assert.That(result, Has.Count.EqualTo(reviews.Count));
            Assert.That(result[0].Id, Is.EqualTo(reviews[0].Id));
            Assert.That(result[0].Title, Is.EqualTo(reviews[0].Title));
            Assert.That(result[0].Description, Is.EqualTo(reviews[0].Description));
            Assert.That(result[0].PublishedTime, Is.EqualTo(reviews[0].PublishedTime));
            Assert.That(result[0].IconId, Is.EqualTo(reviews[0].IconId));
            Assert.That(result[0].Rank, Is.EqualTo(user.Rank));
            Assert.That(result[0].RankImageUrl, Is.EqualTo(expectedRankImg));
            Assert.That(result[0].Rating, Is.EqualTo(reviews[0].Rating));
            Assert.That(result[0].UserId, Is.EqualTo(user.Id));
            Assert.That(result[0].Username, Is.EqualTo(user.Name));
            Assert.That(result[0].UserProfilePictureUrl, Is.EqualTo(user.ProfilePictureUrl));
        }


        // GetAllReviewsByUserIdAsync
        [Test]
        public void GetAllReviewsByUserIdAsync_WhenUserDoesNotExist_ThrowsKeyNotFoundException()
        {
            // Arrange
            _mockUserManager
                .Setup(m => m.FindByIdAsync(It.IsAny<string>()))
                .ReturnsAsync((ApplicationUser?)null);

            // Act & Assert
            Assert.ThrowsAsync<KeyNotFoundException>(async () =>
                await _reviewService.GetAllReviewsByUserIdAsync("invalid-user"));

            _reviewRepository.Verify(r => r.GetAllReviewsByUserIdAsync(It.IsAny<string>()), Times.Never);
        }

        [Test]
        public async Task GetAllReviewsByUserIdAsync_WhenUserExists_ReturnsMappedReviews()
        {
            // Arrange
            var user = SeedUser();
            var reviews = SeedReviews(user);

            _mockUserManager
                .Setup(m => m.FindByIdAsync(user.Id))
                .ReturnsAsync(user);

            _reviewRepository
                .Setup(r => r.GetAllReviewsByUserIdAsync(user.Id))
                .ReturnsAsync(reviews);

            // Act
            var result = (await _reviewService.GetAllReviewsByUserIdAsync(user.Id)).ToList();

            // Assert
            Assert.That(result, Has.Count.EqualTo(reviews.Count));
            Assert.That(result[0].Id, Is.EqualTo(reviews[0].Id));
            Assert.That(result[0].Title, Is.EqualTo(reviews[0].Title));
            Assert.That(result[0].Rating, Is.EqualTo(reviews[0].Rating));
        }


        // GetReviewByIdAsync
        [Test]
        public void GetReviewByIdAsync_WhenReviewDoesNotExist_ThrowsKeyNotFoundException()
        {
            // Arrange
            int invalidId = 999;
            _reviewRepository
                .Setup(r => r.GetReviewByIdAsync(invalidId))
                .ReturnsAsync((Review?)null);

            // Act & Assert
            Assert.ThrowsAsync<KeyNotFoundException>(async () =>
                await _reviewService.GetReviewByIdAsync(invalidId));
        }

        [Test]
        public async Task GetReviewByIdAsync_WhenReviewExists_ReturnsMappedReviewViewModel()
        {
            // Arrange
            var user = SeedUser();
            var review = SeedReviews(user).First();
            string expectedRankImg = "titan-rank.png";

            _reviewRepository
                .Setup(r => r.GetReviewByIdAsync(review.Id))
                .ReturnsAsync(review);

            _mockUserService
                .Setup(u => u.GetRankImage(user.Rank))
                .Returns(expectedRankImg);

            // Act
            var result = await _reviewService.GetReviewByIdAsync(review.Id);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Id, Is.EqualTo(review.Id));
            Assert.That(result.Title, Is.EqualTo(review.Title));
            Assert.That(result.Description, Is.EqualTo(review.Description));
            Assert.That(result.IconId, Is.EqualTo(review.IconId));
            Assert.That(result.PublishedTime, Is.EqualTo(review.PublishedTime));
            Assert.That(result.Rank, Is.EqualTo(user.Rank));
            Assert.That(result.RankImageUrl, Is.EqualTo(expectedRankImg));
            Assert.That(result.Rating, Is.EqualTo(review.Rating));
            Assert.That(result.UserId, Is.EqualTo(review.UserId));
            Assert.That(result.Username, Is.EqualTo(review.Username));
        }


        // UpdateReviewAsync
        [TestCase(0)]
        [TestCase(-5)]
        public async Task UpdateReviewAsync_WhenIdIsInvalid_ReturnsFalse(int invalidId)
        {
            // Arrange
            var inputModel = SeedReviewInputModel();

            // Act
            var result = await _reviewService.UpdateReviewAsync(invalidId, inputModel);

            // Assert
            Assert.That(result, Is.False);
            _reviewRepository.Verify(r => r.GetByIdAsync(It.IsAny<int>()), Times.Never);
            _reviewRepository.Verify(r => r.Update(It.IsAny<Review>()), Times.Never);
        }

        [Test]
        public async Task UpdateReviewAsync_WhenIdIsValid_UpdatesReviewAndReturnsTrue()
        {
            // Arrange
            var user = SeedUser();
            var existingReview = SeedReviews(user).First();
            var inputModel = new ReviewInputModel
            {
                Title = "Обновено заглавие",
                Description = "Обновено описание на ревюто."
            };

            _reviewRepository
                .Setup(r => r.GetByIdAsync(existingReview.Id))
                .ReturnsAsync(existingReview);

            // Act
            var result = await _reviewService.UpdateReviewAsync(existingReview.Id, inputModel);

            // Assert
            Assert.That(result, Is.True);
            Assert.That(existingReview.Title, Is.EqualTo(inputModel.Title));
            Assert.That(existingReview.Description, Is.EqualTo(inputModel.Description));
            _reviewRepository.Verify(r => r.Update(existingReview), Times.Once);
            _reviewRepository.Verify(r => r.SaveAsync(), Times.Once);
        }
    }
}
