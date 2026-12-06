using icons.Data;
using icons.Data.Common;
using icons.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace icons.Tests.Repositories
{
    [TestFixture]
    public class LeaderboardRepositoryTests
    {
        private ApplicationDbContext _context;
        private Mock<UserManager<ApplicationUser>> _mockUserManager;
        private LeaderboardRepository _repository;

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

            _mockUserManager
                .Setup(m => m.Users)
                .Returns(_context.Users);

            _repository = new LeaderboardRepository(_mockUserManager.Object);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        private async Task SeedDatabaseAsync()
        {
            var users = new List<ApplicationUser>
            {
                new ApplicationUser
                {
                    Id = "user-1",
                    Name = "Asta",
                    UserName = "asta@test.com",
                    ProfilePictureUrl = "url1",
                    Elixir = 1500,
                    IsDeleted = false
                },
                new ApplicationUser
                {
                    Id = "user-2",
                    Name = "Yuno",
                    UserName = "yuno@test.com",
                    ProfilePictureUrl = "url2",
                    Elixir = 3200,
                    IsDeleted = false
                },
                new ApplicationUser
                {
                    Id = "user-3",
                    Name = "Nozel",
                    UserName = "nozel@test.com",
                    ProfilePictureUrl = "url3",
                    Elixir = 2700,
                    IsDeleted = false
                },
                new ApplicationUser
                {
                    Id = "user-deleted",
                    Name = "DeletedUser",
                    UserName = "deleted@test.com",
                    ProfilePictureUrl = "url4",
                    Elixir = 9999,
                    IsDeleted = true
                }
            };

            await _context.Users.AddRangeAsync(users);
            await _context.SaveChangesAsync();
        }


        // GetAllUsersAsync
        [Test]
        public async Task GetAllUsersAsync_WhenThereAreNoUsers_ReturnsEmptyCollection()
        {
            // Act
            var result = await _repository.GetAllUsersAsync();

            // Assert
            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task GetAllUsersAsync_WhenOnlyDeletedUsersExist_ReturnsEmptyCollection()
        {
            // Arrange
            var deletedUser = new ApplicationUser
            {
                Id = "user-deleted",
                Name = "DeletedUser",
                UserName = "deleted@test.com",
                ProfilePictureUrl = "url",
                Elixir = 5000,
                IsDeleted = true
            };

            await _context.Users.AddAsync(deletedUser);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetAllUsersAsync();

            // Assert
            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task GetAllUsersAsync_WhenActiveAndDeletedUsersExist_ReturnsOnlyActiveUsersOrderedByElixirDesc()
        {
            // Arrange
            await SeedDatabaseAsync();

            // Act
            var result = (await _repository.GetAllUsersAsync()).ToList();

            // Assert
            Assert.That(result, Has.Count.EqualTo(3));
            Assert.That(result.Any(u => u.Id == "user-deleted"), Is.False);
            Assert.That(result[0].Id, Is.EqualTo("user-2")); // 3200
            Assert.That(result[1].Id, Is.EqualTo("user-3")); // 2700
            Assert.That(result[2].Id, Is.EqualTo("user-1")); // 1500
        }
    }
}
