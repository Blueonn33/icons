using AutoMapper;
using icons.Core.Mappings;
using icons.Core.Services;
using icons.Data.Common;
using icons.Data.Models;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace icons.Tests.Services
{
    [TestFixture]
    public class LeaderboardServiceTests
    {
        private Mock<ILeaderboardRepository> _mockRepository;
        private LeaderboardService _leaderboardService;
        private IMapper _mapper;

        [SetUp]
        public void SetUp()
        {
            _mockRepository = new Mock<ILeaderboardRepository>();

            var mapperConfig = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<LeaderboardProfile>();
            }, NullLoggerFactory.Instance);

            _mapper = mapperConfig.CreateMapper();

            _leaderboardService = new LeaderboardService(_mockRepository.Object, _mapper);
        }

        private List<ApplicationUser> SeedUsers()
        {
            var users = new List<ApplicationUser>
            {
                new ApplicationUser
                {
                    Id = "user-1",
                    Name = "Nozel Silva",
                    UserName = "nozel@test.com",
                    ProfilePictureUrl = "url1",
                    IsDeleted = false,
                    Elixir = 17111,
                    Icons = new List<Icon>
                    {
                        new Icon
                        {
                            Id = 1,
                            Title = "Icon 1",
                            Description = "Описание 1",
                            ImageUrl = "img1",
                            AverageRating = 4.5,
                            PublishedTime = new DateTime(2026, 5, 10),
                            UserId = "user-1",
                            Username = "Nozel Silva",
                            UserProfilePictureUrl = "url1"
                        },
                        new Icon
                        {
                            Id = 2,
                            Title = "Icon 2",
                            Description = "Описание 2",
                            ImageUrl = "img2",
                            AverageRating = 4.8,
                            PublishedTime = new DateTime(2026, 6, 15),
                            UserId = "user-1",
                            Username = "Nozel Silva",
                            UserProfilePictureUrl = "url1"
                        }
                    }
                },
                new ApplicationUser
                {
                    Id = "user-2",
                    Name = "Noelle Silva",
                    UserName = "noelle@test.com",
                    ProfilePictureUrl = "url2",
                    IsDeleted = false,
                    Elixir = 4332,
                    Icons = new List<Icon>
                    {
                        new Icon
                        {
                            Id = 3,
                            Title = "Icon 3",
                            Description = "Описание 3",
                            ImageUrl = "img3",
                            AverageRating = 4.9,
                            PublishedTime = new DateTime(2026, 7, 1),
                            UserId = "user-2",
                            Username = "Noelle Silva",
                            UserProfilePictureUrl = "url2"
                        }
                    }
                }
            };

            return users;
        }


        // GetAllUsersAsync
        [Test]
        public async Task GetAllUsersAsync_WhenThereAreNoUsers_ReturnsEmptyCollection()
        {
            // Arrange
            _mockRepository
                .Setup(r => r.GetAllUsersAsync())
                .ReturnsAsync(new List<ApplicationUser>());

            // Act
            var result = await _leaderboardService.GetAllUsersAsync();

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Users, Is.Empty);
            _mockRepository.Verify(r => r.GetAllUsersAsync(), Times.Once);
        }

        [Test]
        public async Task GetAllUsersAsync_WhenThereAreUsers_ReturnsUsersCollection()
        {
            // Arrange
            var users = SeedUsers();

            _mockRepository
                .Setup(r => r.GetAllUsersAsync())
                .ReturnsAsync(users);

            // Act
            var result = await _leaderboardService.GetAllUsersAsync();

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Users, Is.Not.Empty);
            Assert.That(result.Users.Count(), Is.EqualTo(2));
            Assert.That(result.Users.First().Elixir, Is.EqualTo(17111));
            _mockRepository.Verify(r => r.GetAllUsersAsync(), Times.Once);
        }
    }
}
