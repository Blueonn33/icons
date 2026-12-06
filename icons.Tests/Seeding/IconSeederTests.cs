using icons.Data;
using icons.Data.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace icons.Tests.Seeding
{
    [TestFixture]
    public class IconSeederTests
    {
        private static ServiceProvider CreateServiceProvider(string dbName)
        {
            var services = new ServiceCollection();
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseInMemoryDatabase(databaseName: dbName));

            return services.BuildServiceProvider();
        }

        [Test]
        public async Task SeedIconsAsync_WhenDatabaseIsEmpty_SeedsThreeIcons()
        {
            // Arrange
            using var serviceProvider = CreateServiceProvider(Guid.NewGuid().ToString());

            // Act
            await IconSeeder.SeedIconsAsync(serviceProvider);

            // Assert
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var icons = await context.Icons.OrderBy(i => i.Id).ToListAsync();
            Assert.That(icons, Has.Count.EqualTo(3));
            Assert.That(icons.Select(i => i.Title), Is.EquivalentTo(new[]
            {
                "Marin Kitagawa",
                "Levi Ackerman",
                "Orihime Inoue"
            }));
        }

        [Test]
        public async Task SeedIconsAsync_WhenIconsAlreadyExist_DoesNotDuplicateIcons()
        {
            // Arrange
            string dbName = Guid.NewGuid().ToString();
            using var serviceProvider = CreateServiceProvider(dbName);

            await IconSeeder.SeedIconsAsync(serviceProvider);

            // Act
            await IconSeeder.SeedIconsAsync(serviceProvider);

            // Assert
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            int count = await context.Icons.CountAsync();
            Assert.That(count, Is.EqualTo(3));
        }
    }
}