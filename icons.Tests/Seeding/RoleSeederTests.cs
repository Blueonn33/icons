using icons.Data.Constants;
using icons.Data.Seed;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace icons.Tests.Seeding
{
    [TestFixture]
    public class RoleSeederTests
    {
        private Mock<RoleManager<IdentityRole>> _mockRoleManager = null!;
        private ServiceProvider _serviceProvider = null!;

        [SetUp]
        public void SetUp()
        {
            var storeMock = new Mock<IRoleStore<IdentityRole>>();
            _mockRoleManager = new Mock<RoleManager<IdentityRole>>(
                storeMock.Object, null!, null!, null!, null!);

            var services = new ServiceCollection();
            services.AddSingleton(_mockRoleManager.Object);
            _serviceProvider = services.BuildServiceProvider();
        }

        [TearDown]
        public void TearDown()
        {
            _serviceProvider.Dispose();
        }

        [Test]
        public async Task SeedRolesAsync_WhenRolesDoNotExist_CreatesAdminModeratorAndUserRoles()
        {
            // Arrange
            _mockRoleManager
                .Setup(rm => rm.RoleExistsAsync(It.IsAny<string>()))
                .ReturnsAsync(false);

            _mockRoleManager
                .Setup(rm => rm.CreateAsync(It.IsAny<IdentityRole>()))
                .ReturnsAsync(IdentityResult.Success);

            // Act
            await RoleSeeder.SeedRolesAsync(_serviceProvider);

            // Assert
            _mockRoleManager.Verify(rm => rm.RoleExistsAsync(Roles.Admin), Times.Once);
            _mockRoleManager.Verify(rm => rm.RoleExistsAsync(Roles.Moderator), Times.Once);
            _mockRoleManager.Verify(rm => rm.RoleExistsAsync(Roles.User), Times.Once);

            _mockRoleManager.Verify(rm => rm.CreateAsync(It.Is<IdentityRole>(r => r.Name == Roles.Admin)), Times.Once);
            _mockRoleManager.Verify(rm => rm.CreateAsync(It.Is<IdentityRole>(r => r.Name == Roles.Moderator)), Times.Once);
            _mockRoleManager.Verify(rm => rm.CreateAsync(It.Is<IdentityRole>(r => r.Name == Roles.User)), Times.Once);
        }

        [Test]
        public async Task SeedRolesAsync_WhenRolesAlreadyExist_DoesNotCreateRoles()
        {
            // Arrange
            _mockRoleManager
                .Setup(rm => rm.RoleExistsAsync(It.IsAny<string>()))
                .ReturnsAsync(true);

            // Act
            await RoleSeeder.SeedRolesAsync(_serviceProvider);

            // Assert
            _mockRoleManager.Verify(rm => rm.RoleExistsAsync(It.IsAny<string>()), Times.Exactly(3));
            _mockRoleManager.Verify(rm => rm.CreateAsync(It.IsAny<IdentityRole>()), Times.Never);
        }
    }
}