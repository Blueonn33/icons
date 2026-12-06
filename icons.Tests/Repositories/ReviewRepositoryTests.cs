using icons.Data;
using icons.Data.Common;
using icons.Data.Enums;
using icons.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace icons.Tests.Repositories
{
    [TestFixture]
    public class ReviewRepositoryTests
    {
        private ApplicationDbContext _context;
        private ReviewRepository _repository;
        private Mock<UserManager<ApplicationUser>> _mockUserManager;

        [SetUp]
        public void SetUp()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);

            var userStoreMock = new Mock<IUserStore<ApplicationUser>>();
            _mockUserManager = new Mock<UserManager<ApplicationUser>>(
                userStoreMock.Object, null!, null!, null!, null!, null!, null!, null!, null!);

            _repository = new ReviewRepository(_context, _mockUserManager.Object);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        private async Task SeedDatabaseAsync()
        {
            var user1 = new ApplicationUser
            {
                Id = "user-1",
                Name = "Nozel Silva",
                UserName = "nozel@test.com",
                ProfilePictureUrl = "url1",
                IsDeleted = false
            };

            var user2 = new ApplicationUser
            {
                Id = "user-2",
                Name = "Noelle Silva",
                UserName = "noelle@test.com",
                ProfilePictureUrl = "url2",
                IsDeleted = false
            };

            await _context.Users.AddRangeAsync(user1, user2);

            var icon1 = new Icon
            {
                Id = 1,
                Title = "Yami Sukehiro",
                Description = "Описание 1",
                ImageUrl = "img1",
                AverageRating = 4.0,
                PublishedTime = new DateTime(2026, 5, 10),
                UserId = user1.Id,
                User = user1,
                Username = user1.Name,
                UserProfilePictureUrl = user1.ProfilePictureUrl
            };

            var icon2 = new Icon
            {
                Id = 2,
                Title = "Asta",
                Description = "Описание 2",
                ImageUrl = "img2",
                AverageRating = 0,
                PublishedTime = new DateTime(2026, 5, 12),
                UserId = user1.Id,
                User = user1,
                Username = user1.Name,
                UserProfilePictureUrl = user1.ProfilePictureUrl
            };

            await _context.Icons.AddRangeAsync(icon1, icon2);

            var reviews = new List<Review>
            {
                new Review
                {
                    Id = 1,
                    IconId = 1,
                    Title = "Ревю 1 - Средно",
                    Description = "Описание 1",
                    Rating = EnumReviewRating.Good,
                    PublishedTime = new DateTime(2026, 5, 15),
                    UserId = user1.Id,
                    User = user1,
                    Username = user1.Name,
                    UserProfilePictureUrl = user1.ProfilePictureUrl
                },
                new Review
                {
                    Id = 2,
                    IconId = 1,
                    Title = "Ревю 2 - Отлично",
                    Description = "Описание 2",
                    Rating = EnumReviewRating.Excellent,
                    PublishedTime = new DateTime(2026, 6, 20),
                    UserId = user2.Id,
                    User = user2,
                    Username = user2.Name,
                    UserProfilePictureUrl = user2.ProfilePictureUrl
                },
                new Review
                {
                    Id = 3,
                    IconId = 1,
                    Title = "Ревю 3 - Слабо",
                    Description = "Описание 3",
                    Rating = EnumReviewRating.Poor,
                    PublishedTime = new DateTime(2026, 4, 10),
                    UserId = user1.Id,
                    User = user1,
                    Username = user1.Name,
                    UserProfilePictureUrl = user1.ProfilePictureUrl
                }
            };

            await _context.Reviews.AddRangeAsync(reviews);
            await _context.SaveChangesAsync();
        }


        // GetReviewByIdAsync
        [Test]
        [TestCase(-1)]
        [TestCase(0)]
        [TestCase(999)]
        public async Task GetReviewByIdAsync_WhenIdIsInvalid_ReturnsNull(int id)
        {
            // Arrange
            await SeedDatabaseAsync();
            _context.ChangeTracker.Clear();

            // Act
            var review = await _repository.GetReviewByIdAsync(id);

            // Assert
            Assert.That(review, Is.Null);
        }

        [Test]
        public async Task GetReviewByIdAsync_WhenReviewExists_ReturnsReviewWithIncludedUser()
        {
            // Arrange
            await SeedDatabaseAsync();
            _context.ChangeTracker.Clear();

            // Act
            var review = await _repository.GetReviewByIdAsync(1);

            // Assert
            Assert.That(review, Is.Not.Null);
            Assert.That(review!.Id, Is.EqualTo(1));
            Assert.That(review.Title, Is.EqualTo("Ревю 1 - Средно"));
            Assert.That(review.User, Is.Not.Null);
            Assert.That(review.User.Name, Is.EqualTo("Nozel Silva"));
        }


        // GetAllReviewsByIconIdSortedAsync
        [Test]
        [TestCase(-1)]
        [TestCase(0)]
        [TestCase(999)]
        public async Task GetAllReviewsByIconIdSortedAsync_WhenIconDoesNotExist_ThrowsKeyNotFoundException(int invalidIconId)
        {
            // Arrange
            await SeedDatabaseAsync();

            // Act & Assert
            Assert.ThrowsAsync<KeyNotFoundException>(async () =>
                await _repository.GetAllReviewsByIconIdSortedAsync(invalidIconId, EnumReviewSortOptions.DateDesc));
        }

        [Test]
        public async Task GetAllReviewsByIconIdSortedAsync_WhenIconExistsButHasNoReviews_ReturnsEmptyCollection()
        {
            // Arrange
            await SeedDatabaseAsync();

            // Act
            var reviews = await _repository.GetAllReviewsByIconIdSortedAsync(2, EnumReviewSortOptions.DateDesc);

            // Assert
            Assert.That(reviews, Is.Empty);
        }

        [Test]
        [TestCase(EnumReviewSortOptions.DateDesc, new[] { 2, 1, 3 })]
        [TestCase(EnumReviewSortOptions.DateAsc, new[] { 3, 1, 2 })]
        [TestCase(EnumReviewSortOptions.RatingDesc, new[] { 2, 1, 3 })]
        [TestCase(EnumReviewSortOptions.RatingAsc, new[] { 3, 1, 2 })]
        public async Task GetAllReviewsByIconIdSortedAsync_WhenValidSortOptionIsProvided_ReturnsReviewsInExpectedOrderWithUser(
            EnumReviewSortOptions sortOption,
            int[] expectedIds)
        {
            // Arrange
            await SeedDatabaseAsync();
            _context.ChangeTracker.Clear();

            // Act
            var reviews = (await _repository.GetAllReviewsByIconIdSortedAsync(1, sortOption)).ToList();

            // Assert
            Assert.That(reviews, Has.Count.EqualTo(3));
            Assert.That(reviews.Select(r => r.Id).ToArray(), Is.EqualTo(expectedIds));
            Assert.That(reviews.All(r => r.User != null), Is.True);
        }

        [Test]
        public async Task GetAllReviewsByIconIdSortedAsync_WhenDefaultSortOptionIsUsed_ReturnsReviewsOrderedByDateDesc()
        {
            // Arrange
            await SeedDatabaseAsync();
            var invalidSortOption = (EnumReviewSortOptions)99;

            // Act
            var reviews = (await _repository.GetAllReviewsByIconIdSortedAsync(1, invalidSortOption)).ToList();

            // Assert
            Assert.That(reviews.Select(r => r.Id).ToArray(), Is.EqualTo(new[] { 2, 1, 3 }));
        }

        [Test]
        public async Task GetAllReviewsByIconIdSortedAsync_WhenIconHasMoreThan20Reviews_ReturnsOnlyTop20()
        {
            // Arrange
            var user = new ApplicationUser
            {
                Id = "user-bulk",
                Name = "BulkUser",
                UserName = "bulk@test.com",
                ProfilePictureUrl = "url"
            };

            var icon = new Icon
            {
                Id = 10,
                Title = "Bulk Icon",
                Description = "Description",
                ImageUrl = "img",
                PublishedTime = new DateTime(2026, 5, 1),
                UserId = user.Id,
                User = user,
                Username = user.Name,
                UserProfilePictureUrl = user.ProfilePictureUrl
            };

            await _context.Users.AddAsync(user);
            await _context.Icons.AddAsync(icon);

            var bulkReviews = new List<Review>();
            for (int i = 1; i <= 25; i++)
            {
                bulkReviews.Add(new Review
                {
                    Id = 100 + i,
                    IconId = icon.Id,
                    Title = $"Review {i}",
                    Description = "Description",
                    Rating = EnumReviewRating.Good,
                    PublishedTime = new DateTime(2026, 5, 1).AddHours(i),
                    UserId = user.Id,
                    User = user,
                    Username = user.Name,
                    UserProfilePictureUrl = user.ProfilePictureUrl
                });
            }

            await _context.Reviews.AddRangeAsync(bulkReviews);
            await _context.SaveChangesAsync();
            _context.ChangeTracker.Clear();

            // Act
            var reviews = (await _repository.GetAllReviewsByIconIdSortedAsync(icon.Id, EnumReviewSortOptions.DateDesc)).ToList();

            // Assert
            Assert.That(reviews, Has.Count.EqualTo(20));
            Assert.That(reviews.First().Id, Is.EqualTo(125));
            Assert.That(reviews.Last().Id, Is.EqualTo(106));
        }


        // GetAllReviewsByUserIdAsync
        [Test]
        [TestCase("invalid-user")]
        [TestCase("")]
        public async Task GetAllReviewsByUserIdAsync_WhenUserDoesNotExist_ThrowsKeyNotFoundException(string invalidUserId)
        {
            // Arrange
            _mockUserManager
                .Setup(m => m.FindByIdAsync(invalidUserId))
                .ReturnsAsync((ApplicationUser?)null);

            // Act & Assert
            Assert.ThrowsAsync<KeyNotFoundException>(async () =>
                await _repository.GetAllReviewsByUserIdAsync(invalidUserId));
        }

        [Test]
        public async Task GetAllReviewsByUserIdAsync_WhenUserExistsButHasNoReviews_ReturnsEmptyCollection()
        {
            // Arrange
            var userWithoutReviews = new ApplicationUser
            {
                Id = "user-empty",
                Name = "EmptyUser",
                UserName = "empty@test.com",
                ProfilePictureUrl = "url"
            };

            _mockUserManager
                .Setup(m => m.FindByIdAsync(userWithoutReviews.Id))
                .ReturnsAsync(userWithoutReviews);

            // Act
            var reviews = await _repository.GetAllReviewsByUserIdAsync(userWithoutReviews.Id);

            // Assert
            Assert.That(reviews, Is.Empty);
        }

        [Test]
        public async Task GetAllReviewsByUserIdAsync_WhenUserExistsAndHasReviews_ReturnsReviewsOrderedByDateDesc()
        {
            // Arrange
            await SeedDatabaseAsync();
            var user1 = await _context.Users.FirstAsync(u => u.Id == "user-1");

            _mockUserManager
                .Setup(m => m.FindByIdAsync(user1.Id))
                .ReturnsAsync(user1);

            // Act
            var reviews = (await _repository.GetAllReviewsByUserIdAsync(user1.Id)).ToList();

            // Assert
            Assert.That(reviews, Has.Count.EqualTo(2));
            Assert.That(reviews[0].Id, Is.EqualTo(1)); // 2026-05-15
            Assert.That(reviews[1].Id, Is.EqualTo(3)); // 2026-04-10
        }
    }
}
