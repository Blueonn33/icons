using icons.Data;
using icons.Data.Common;
using icons.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace icons.Tests.Repositories
{
    [TestFixture]
    public class SourceRepositoryTests
    {
        private static ApplicationDbContext CreateContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;

            return new ApplicationDbContext(options);
        }

        [Test]
        public async Task GetAllSourcesByIconIdAsync_WhenSourcesExist_ReturnsFilteredOrderedAndUpToFive()
        {
            // Arrange
            const int targetIconId = 2;
            const int otherIconId = 99;
            const string userId = "user-1";

            await using var context = CreateContext(Guid.NewGuid().ToString());

            context.Sources.AddRange(
                new Source { Id = 1, IconId = targetIconId, UserId = userId, Name = "Zeta Source", SourceUrl = "https://example.com/z" },
                new Source { Id = 2, IconId = targetIconId, UserId = userId, Name = "Alpha Source", SourceUrl = "https://example.com/a" },
                new Source { Id = 3, IconId = targetIconId, UserId = userId, Name = "Delta Source", SourceUrl = "https://example.com/d" },
                new Source { Id = 4, IconId = targetIconId, UserId = userId, Name = "Beta Source", SourceUrl = "https://example.com/b" },
                new Source { Id = 5, IconId = targetIconId, UserId = userId, Name = "Gamma Source", SourceUrl = "https://example.com/g" },
                new Source { Id = 6, IconId = targetIconId, UserId = userId, Name = "Epsilon Source", SourceUrl = "https://example.com/e" },
                new Source { Id = 7, IconId = otherIconId, UserId = userId, Name = "Other Icon Source", SourceUrl = "https://example.com/o" }
            );
            await context.SaveChangesAsync();

            var repository = new SourceRepository(context);

            // Act
            var result = (await repository.GetAllSourcesByIconIdAsync(targetIconId)).ToList();

            // Assert
            Assert.That(result, Has.Count.EqualTo(5));
            Assert.That(result.All(s => s.IconId == targetIconId), Is.True);
            Assert.That(result.Select(s => s.Name), Is.EqualTo(new[]
            {
                "Alpha Source",
                "Beta Source",
                "Delta Source",
                "Epsilon Source",
                "Gamma Source"
            }));
        }

        [Test]
        public async Task GetAllSourcesByIconIdAsync_WhenNoMatchingSourcesExist_ReturnsEmptyCollection()
        {
            // Arrange
            await using var context = CreateContext(Guid.NewGuid().ToString());

            context.Sources.Add(new Source
            {
                Id = 1,
                IconId = 10,
                UserId = "user-1",
                Name = "Existing Source",
                SourceUrl = "https://example.com/10"
            });
            await context.SaveChangesAsync();

            var repository = new SourceRepository(context);

            // Act
            var result = await repository.GetAllSourcesByIconIdAsync(404);

            // Assert
            Assert.That(result, Is.Empty);
        }
    }
}