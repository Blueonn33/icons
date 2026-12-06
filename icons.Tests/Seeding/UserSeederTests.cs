using icons.Data.Constants;
using icons.Data.Enums;
using icons.Data.Models;
using icons.Data.Seed;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace icons.Tests.Seeding
{
    [TestFixture]
    public class UserSeederTests
    {
        private Mock<UserManager<ApplicationUser>> _mockUserManager = null!;
        private ServiceProvider _serviceProvider = null!;

        [SetUp]
        public void SetUp()
        {
            var storeMock = new Mock<IUserStore<ApplicationUser>>();
            _mockUserManager = new Mock<UserManager<ApplicationUser>>(
                storeMock.Object, null!, null!, null!, null!, null!, null!, null!, null!);

            var services = new ServiceCollection();
            services.AddSingleton(_mockUserManager.Object);
            _serviceProvider = services.BuildServiceProvider();
        }

        [TearDown]
        public void TearDown()
        {
            _serviceProvider.Dispose();
        }

        [Test]
        public async Task SeedUsersAsync_WhenUsersDoNotExist_CreatesUsersAndAssignsRoles()
        {
            // Arrange
            _mockUserManager
                .Setup(um => um.FindByEmailAsync(It.IsAny<string>()))
                .ReturnsAsync((ApplicationUser?)null);

            _mockUserManager
                .Setup(um => um.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()))
                .ReturnsAsync(IdentityResult.Success);

            _mockUserManager
                .Setup(um => um.AddToRoleAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()))
                .ReturnsAsync(IdentityResult.Success);

            // Act
            await UserSeeder.SeedUsersAsync(_serviceProvider);

            // Assert
            _mockUserManager.Verify(um => um.FindByEmailAsync("levi119@gmail.com"), Times.Once);
            _mockUserManager.Verify(um => um.FindByEmailAsync("byakuya117@gmail.com"), Times.Once);
            _mockUserManager.Verify(um => um.FindByEmailAsync("admin@icons.com"), Times.Once);

            _mockUserManager.Verify(um => um.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()), Times.Exactly(3));
            _mockUserManager.Verify(um => um.AddToRoleAsync(It.Is<ApplicationUser>(u => u.Email == "levi119@gmail.com"), Roles.User), Times.Once);
            _mockUserManager.Verify(um => um.AddToRoleAsync(It.Is<ApplicationUser>(u => u.Email == "byakuya117@gmail.com"), Roles.User), Times.Once);
            _mockUserManager.Verify(um => um.AddToRoleAsync(It.Is<ApplicationUser>(u => u.Email == "admin@icons.com"), Roles.Admin), Times.Once);
        }

        [Test]
        public async Task SeedUsersAsync_WhenUsersAlreadyExist_DoesNotCreateDuplicates()
        {
            // Arrange
            _mockUserManager
                .Setup(um => um.FindByEmailAsync(It.IsAny<string>()))
                .ReturnsAsync(new ApplicationUser { Email = "existing@icons.com" });

            // Act
            await UserSeeder.SeedUsersAsync(_serviceProvider);

            // Assert
            _mockUserManager.Verify(um => um.FindByEmailAsync(It.IsAny<string>()), Times.Exactly(3));
            _mockUserManager.Verify(um => um.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()), Times.Never);
            _mockUserManager.Verify(um => um.AddToRoleAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()), Times.Never);
        }

        [Test]
        public void CreateUserWithRole_WhenCreateAsyncFails_ThrowsExceptionWithEmailAndErrors()
        {
            // Arrange
            const string email = "fail@icons.com";
            var failedResult = IdentityResult.Failed(new IdentityError { Description = "Invalid password" });

            _mockUserManager
                .Setup(um => um.FindByEmailAsync(email))
                .ReturnsAsync((ApplicationUser?)null);

            _mockUserManager
                .Setup(um => um.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()))
                .ReturnsAsync(failedResult);

            // Act & Assert
            var ex = Assert.ThrowsAsync<Exception>(async () =>
                await UserSeeder.CreateUserWithRole(
                    _mockUserManager.Object,
                    "id-1",
                    email,
                    "bad",
                    "Test User",
                    "https://example.com/avatar.png",
                    100,
                    EnumUserElixirRank.Admin,
                    new DateTime(2026, 7, 1),
                    Roles.User));

            Assert.That(ex!.Message, Does.Contain(email));
            _mockUserManager.Verify(um => um.AddToRoleAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()), Times.Never);
        }
    }
}