using icons.Data;
using icons.Data.Common;
using icons.Data.Enums;
using icons.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace icons.Tests.Repositories
{
    [TestFixture]
    public class IconRepositoryTests
    {
        private ApplicationDbContext _context;
        private IconRepository _repository;

        [SetUp]
        public void SetUp()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);
            _repository = new IconRepository(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        private async Task SeedDatabaseAsync()
        {
            var activeUser = new ApplicationUser
            {
                Id = "user-1",
                Name = "ActiveUser",
                UserName = "active@test.com",
                ProfilePictureUrl = "url1",
                IsDeleted = false
            };

            var deletedUser = new ApplicationUser
            {
                Id = "user-2",
                Name = "DeletedUser",
                UserName = "deleted@test.com",
                ProfilePictureUrl = "url2",
                IsDeleted = true
            };

            await _context.Users.AddRangeAsync(activeUser, deletedUser);

            var icons = new List<Icon>
            {
                new Icon
                {
                    Id = 1,
                    Title = "Nozel Silva",
                    Description = "Описание 1",
                    ImageUrl = "img1",
                    AverageRating = 4.2,
                    PublishedTime = new DateTime(2026, 5, 10),
                    UserId = activeUser.Id,
                    User = activeUser,
                    Username = activeUser.Name,
                    UserProfilePictureUrl = activeUser.ProfilePictureUrl,
                    Reviews = new List<Review>
                    {
                        new Review
                        {
                            Id = 1,
                            IconId = 1,
                            Title = "Ревю 1",
                            Description = "Супер",
                            Rating = EnumReviewRating.Good,
                            UserId = activeUser.Id,
                            Username = activeUser.Name,
                            UserProfilePictureUrl = activeUser.ProfilePictureUrl,
                            PublishedTime = new DateTime(2026, 5, 11)
                        }
                    },
                    Sources = new List<Source>
                    {
                        new Source { Id = 1, IconId = 1, Name = "Wiki", SourceUrl = "https://wiki.test", UserId = activeUser.Id}
                    }
                },
                new Icon
                {
                    Id = 2,
                    Title = "Noelle Silva",
                    Description = "Описание 2",
                    ImageUrl = "img2",
                    AverageRating = 4.9,
                    PublishedTime = new DateTime(2026, 6, 15),
                    UserId = activeUser.Id,
                    User = activeUser,
                    Username = activeUser.Name,
                    UserProfilePictureUrl = activeUser.ProfilePictureUrl,
                },
                new Icon
                {
                    Id = 3,
                    Title = "Asta",
                    Description = "Описание 3",
                    ImageUrl = "img3",
                    AverageRating = 3.5,
                    PublishedTime = new DateTime(2026, 4, 1),
                    UserId = activeUser.Id,
                    User = activeUser,
                    Username = activeUser.Name,
                    UserProfilePictureUrl = activeUser.ProfilePictureUrl,
                },
                new Icon
                {
                    Id = 4,
                    Title = "Yami Sukehiro",
                    Description = "Описание 4",
                    ImageUrl = "img4",
                    AverageRating = 5.0,
                    PublishedTime = new DateTime(2026, 7, 20),
                    UserId = deletedUser.Id,
                    User = deletedUser,
                    Username = deletedUser.Name,
                    UserProfilePictureUrl = deletedUser.ProfilePictureUrl,
                }
            };

            await _context.Icons.AddRangeAsync(icons);
            await _context.SaveChangesAsync();
        }


        // GetIconsCountAsync
        [Test]
        public async Task GetIconsCountAsync_WhenThereAreNoIcons_ReturnsZero()
        {
            // Act
            var iconsCount = await _repository.GetIconsCountAsync();

            // Assert
            Assert.That(iconsCount, Is.EqualTo(0));
        }

        [Test]
        public async Task GetIconsCountAsync_WhenThereAreIcons_ReturnsActualSize()
        {
            // Arrange
            await SeedDatabaseAsync();

            // Act
            var iconsCount = await _repository.GetIconsCountAsync();

            // Assert
            Assert.That(iconsCount, Is.EqualTo(3));
        }


        // GetIconWithReviewsByIdAsync
        [Test]
        [TestCase(0)]
        [TestCase(-17)]
        [TestCase(1117)]
        public async Task GetIconWithReviewsByIdAsync_WhenIconIdIsInvalid_ReturnsNull(int id)
        {
            // Arrange
            await SeedDatabaseAsync();
            _context.ChangeTracker.Clear();

            // Act
            var icon = await _repository.GetIconWithReviewsByIdAsync(id);

            // Assert
            Assert.That(icon, Is.Null);
        }

        [Test]
        [TestCase(2)]
        public async Task GetIconWithReviewsByIdAsync_WhenIconExistsButHasNoReviews_ReturnsIconWithEmptyReviews(int id)
        {
            // Arrange
            await SeedDatabaseAsync();
            _context.ChangeTracker.Clear();

            // Act
            var icon = await _repository.GetIconWithReviewsByIdAsync(id);

            // Assert
            Assert.That(icon, Is.Not.Null);
            Assert.That(icon.Reviews, Is.Empty);
            Assert.That(icon.User, Is.Not.Null);
        }

        [Test]
        [TestCase(1)]
        public async Task GetIconWithReviewsByIdAsync_WhenIconExistsAndHasReviews_ReturnsIconWithReviews(int id)
        {
            // Arrange
            await SeedDatabaseAsync();
            _context.ChangeTracker.Clear();

            // Act
            var icon = await _repository.GetIconWithReviewsByIdAsync(id);

            // Assert
            Assert.That(icon, Is.Not.Null);
            Assert.That(icon.Reviews, Is.Not.Empty);
            Assert.That(icon.User, Is.Not.Null);
        }


        // GetAllIconsByUserIdAsync
        [Test]
        [TestCase("invalid-id")]
        [TestCase("")]
        public async Task GetAllIconsByUserIdAsync_WhenUserIdIsInvalid_ReturnsEmptyCollection(string userId)
        {
            // Arrange
            await SeedDatabaseAsync();

            // Act
            var icons = await _repository.GetAllIconsByUserIdAsync(userId);

            // Assert
            Assert.That(icons, Is.Empty);
        }

        [Test]
        public async Task GetAllIconsByUserIdAsync_WhenUserIdIsValidButHasNoIcons_ReturnsEmptyCollection()
        {
            // Arrange
            var user = new ApplicationUser
            {
                Id = "user-no-icons",
                Name = "testuser",
                UserName = "testuser",
                ProfilePictureUrl = "url",
                Icons = new List<Icon>()
            };

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            // Act
            var icons = await _repository.GetAllIconsByUserIdAsync(user.Id);

            // Assert
            Assert.That(icons, Is.Empty);
        }

        [Test]
        public async Task GetAllIconsByUserIdAsync_WhenUserIdIsValidAndHasIcons_ReturnsIconsCollection()
        {
            // Arrange
            await SeedDatabaseAsync();
            var userId = "user-1";

            // Act
            var icons = await _repository.GetAllIconsByUserIdAsync(userId);
            var result = icons.ToList();

            // Assert
            Assert.That(result, Is.Not.Empty);
            Assert.That(result.Count(), Is.EqualTo(3));

            var firstIcon = result.First(r => r.PublishedTime == new DateTime(2026, 6, 15));
            var firstInResult = result.First();

            Assert.That(firstIcon.PublishedTime, Is.EqualTo(firstInResult.PublishedTime));
        }

        [Test]
        public async Task GetAllIconsByUserIdAsync_WhenUserHasMoreThan20IconsWithSamePublishedTime_ReturnsTop20OrderedByTitle()
        {
            // Arrange
            var userId = "user-tests";
            var iconsList = new List<Icon>();

            for (int i = 1; i <= 20; i++)
            {
                var icon = new Icon()
                {
                    Id = i,
                    Title = "Test",
                    Description = "Description",
                    PublishedTime = new DateTime(2026, 4, 5).AddMinutes(i),
                    ImageUrl = "url",
                    UserId = userId,
                    UserProfilePictureUrl = "url",
                    Username = "Kartof4e"
                };

                iconsList.Add(icon);
            }

            var icon1 = new Icon()
            {
                Id = 21,
                Title = "A-Test",
                Description = "Description",
                PublishedTime = new DateTime(2026, 12, 12),
                ImageUrl = "url",
                UserId = userId,
                UserProfilePictureUrl = "url",
                Username = "Kartof4e"
            };

            var icon2 = new Icon()
            {
                Id = 22,
                Title = "B-Test",
                Description = "Description",
                PublishedTime = new DateTime(2026, 12, 12),
                ImageUrl = "url",
                UserId = userId,
                UserProfilePictureUrl = "url",
                Username = "Kartof4e"
            };

            iconsList.AddRange(icon2, icon1);

            await _context.Icons.AddRangeAsync(iconsList);
            await _context.SaveChangesAsync();

            // Act
            var icons = await _repository.GetAllIconsByUserIdAsync(userId);
            var result = icons.ToList();

            // Assert
            Assert.That(result, Is.Not.Empty);
            Assert.That(result.Count(), Is.EqualTo(20));
            Assert.That(result[0].Id, Is.EqualTo(21));
            Assert.That(result[1].Id, Is.EqualTo(22));
        }

        // GetIconWithSourcesAndReviewsByIdAsync
        // GetAllIconsSortedQuery
        // GetTop3IconsAsync
    }
}
