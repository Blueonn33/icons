using icons.Data;
using icons.Data.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace icons.Tests.Seeding
{
    [TestFixture]
    public class ReviewSeederTests
    {
        private static ServiceProvider CreateServiceProvider(string dbName)
        {
            var services = new ServiceCollection();
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseInMemoryDatabase(databaseName: dbName));

            return services.BuildServiceProvider();
        }

        [Test]
        public async Task SeedReviewsAsync_WhenDatabaseIsEmpty_SeedsTwoReviews()
        {
            // Arrange
            using var serviceProvider = CreateServiceProvider(Guid.NewGuid().ToString());

            // Act
            await ReviewSeeder.SeedReviewsAsync(serviceProvider);

            // Assert
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var reviews = await context.Reviews.OrderBy(r => r.Id).ToListAsync();
            Assert.That(reviews, Has.Count.EqualTo(2));
            Assert.That(reviews.Select(r => r.Title), Is.EquivalentTo(new[]
            {
                "Nice",
                "OK👍"
            }));
        }

        [Test]
        public async Task SeedReviewsAsync_WhenReviewsAlreadyExist_DoesNotDuplicateReviews()
        {
            // Arrange
            string dbName = Guid.NewGuid().ToString();
            using var serviceProvider = CreateServiceProvider(dbName);

            await ReviewSeeder.SeedReviewsAsync(serviceProvider);

            // Act
            await ReviewSeeder.SeedReviewsAsync(serviceProvider);

            // Assert
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            int count = await context.Reviews.CountAsync();
            Assert.That(count, Is.EqualTo(2));
        }
    }
}