using icons.Data;
using icons.Data.Common;
using icons.Data.Enums;
using icons.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace icons.Tests.Repositories
{
    [TestFixture]
    public class RepositoryTests
    {
        private ApplicationDbContext _context;
        private Repository<Review> _repository;

        [SetUp]
        public void SetUp()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);
            _repository = new Repository<Review>(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        private Review CreateSampleReview(int id = 1, string title = "Тестово ревю")
        {
            return new Review
            {
                Id = id,
                IconId = 1,
                Title = title,
                Description = "Описание на тестовото ревю",
                Rating = EnumReviewRating.Good,
                PublishedTime = new DateTime(2026, 5, 10),
                UserId = "user-1",
                Username = "Nozel Silva",
                UserProfilePictureUrl = "url1"
            };
        }


        // AddAsync & SaveAsync
        [Test]
        public async Task AddAsync_AndSaveAsync_AddsEntityToDatabase()
        {
            // Arrange
            var review = CreateSampleReview();

            // Act
            await _repository.AddAsync(review);
            await _repository.SaveAsync();

            // Assert
            var savedReview = await _context.Reviews.FirstOrDefaultAsync(r => r.Id == review.Id);
            Assert.That(savedReview, Is.Not.Null);
            Assert.That(savedReview!.Title, Is.EqualTo(review.Title));
        }


        // Delete & SaveAsync
        [Test]
        public async Task Delete_AndSaveAsync_RemovesEntityFromDatabase()
        {
            // Arrange
            var review = CreateSampleReview();
            await _context.Reviews.AddAsync(review);
            await _context.SaveChangesAsync();

            // Act
            _repository.Delete(review);
            await _repository.SaveAsync();

            // Assert
            var deletedReview = await _context.Reviews.FirstOrDefaultAsync(r => r.Id == review.Id);
            Assert.That(deletedReview, Is.Null);
        }


        // GetAllAsync
        [Test]
        public async Task GetAllAsync_WhenDatabaseIsEmpty_ReturnsEmptyCollection()
        {
            // Act
            var result = await _repository.GetAllAsync();

            // Assert
            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task GetAllAsync_WhenEntitiesExist_ReturnsAllEntities()
        {
            // Arrange
            var review1 = CreateSampleReview(1, "Ревю 1");
            var review2 = CreateSampleReview(2, "Ревю 2");

            await _context.Reviews.AddRangeAsync(review1, review2);
            await _context.SaveChangesAsync();

            // Act
            var result = (await _repository.GetAllAsync()).ToList();

            // Assert
            Assert.That(result, Has.Count.EqualTo(2));
            Assert.That(result[0].Title, Is.EqualTo("Ревю 1"));
            Assert.That(result[1].Title, Is.EqualTo("Ревю 2"));
        }


        // GetByIdAsync
        [Test]
        public async Task GetByIdAsync_WhenEntityExists_ReturnsEntity()
        {
            // Arrange
            var review = CreateSampleReview();
            await _context.Reviews.AddAsync(review);
            await _context.SaveChangesAsync();
            _context.ChangeTracker.Clear();

            // Act
            var result = await _repository.GetByIdAsync(review.Id);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(review.Id));
            Assert.That(result.Title, Is.EqualTo(review.Title));
        }

        [Test]
        [TestCase(-1)]
        [TestCase(0)]
        [TestCase(999)]
        public void GetByIdAsync_WhenEntityDoesNotExist_ThrowsKeyNotFoundException(int invalidId)
        {
            // Act & Assert
            var ex = Assert.ThrowsAsync<KeyNotFoundException>(async () =>
                await _repository.GetByIdAsync(invalidId));

            Assert.That(ex!.Message, Is.EqualTo($"Entity of type {nameof(Review)} with Id {invalidId} was not found."));
        }


        // Update & SaveAsync
        [Test]
        public async Task Update_AndSaveAsync_ModifiesExistingEntity()
        {
            // Arrange
            var review = CreateSampleReview();
            await _context.Reviews.AddAsync(review);
            await _context.SaveChangesAsync();
            _context.ChangeTracker.Clear();

            // Act
            review.Title = "Обновено заглавие";
            _repository.Update(review);
            await _repository.SaveAsync();

            // Assert
            var updatedReview = await _context.Reviews.FirstAsync(r => r.Id == review.Id);
            Assert.That(updatedReview.Title, Is.EqualTo("Обновено заглавие"));
        }
    }
}
