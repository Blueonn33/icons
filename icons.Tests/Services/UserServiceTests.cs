using AutoMapper;
using icons.Core.Services;
using icons.Data.Constants;
using icons.Data.Enums;
using icons.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging.Abstractions;
using MockQueryable;
using Moq;

namespace icons.Tests.Services
{
    [TestFixture]
    public class UserServiceTests
    {
        private Mock<UserManager<ApplicationUser>> _mockUserManager;
        private IMapper _mapper;
        private UserService _userService;

        [SetUp]
        public void SetUp()
        {
            var userStoreMock = new Mock<IUserStore<ApplicationUser>>();
            _mockUserManager = new Mock<UserManager<ApplicationUser>>(
                userStoreMock.Object, null!, null!, null!, null!, null!, null!, null!, null!);

            var mapperConfig = new MapperConfiguration(cfg =>
            {
                cfg.AddMaps(typeof(UserService).Assembly);
            }, NullLoggerFactory.Instance);

            _mapper = mapperConfig.CreateMapper();

            _userService = new UserService(_mockUserManager.Object, _mapper);
        }

        private ApplicationUser CreateSampleUser(
            string id = "user-1",
            string email = "nozel@test.com",
            int elixir = 2700,
            EnumUserElixirRank rank = EnumUserElixirRank.Titan,
            bool isDeleted = false)
        {
            var sender = new ApplicationUser
            {
                Id = "sender-1",
                Name = "Noelle Silva",
                ProfilePictureUrl = "sender-pic.png"
            };

            var user = new ApplicationUser
            {
                Id = id,
                Email = email,
                UserName = email,
                Name = "Nozel Silva",
                ProfilePictureUrl = "nozel-pic.png",
                DateRegistered = new DateTime(2026, 5, 1),
                Elixir = elixir,
                Rank = rank,
                IsDeleted = isDeleted,
                Icons = new List<Icon>
                {
                    new Icon
                    {
                        Id = 1,
                        Title = "Yami Sukehiro",
                        ImageUrl = "yami.png",
                        PublishedTime = new DateTime(2026, 5, 10),
                        UserId = id
                    }
                },
                Reviews = new List<Review>
                {
                    new Review
                    {
                        Id = 1,
                        Title = "Страхотен герой",
                        Rating = EnumReviewRating.Excellent,
                        PublishedTime = new DateTime(2026, 5, 12),
                        IconId = 1,
                        UserId = id
                    }
                },
                Notes = new List<Note>
                {
                    new Note
                    {
                        Id = 1,
                        Content = "Поздрави!",
                        SenderId = sender.Id,
                        Sender = sender,
                        ReceiverId = id
                    }
                }
            };

            return user;
        }


        // GetUserProfileAsync
        [Test]
        public void GetUserProfileAsync_WhenUserDoesNotExist_ThrowsKeyNotFoundException()
        {
            // Arrange
            var mockUsers = new List<ApplicationUser>().BuildMock();
            _mockUserManager
                .Setup(m => m.Users)
                .Returns(mockUsers);

            // Act & Assert
            var ex = Assert.ThrowsAsync<KeyNotFoundException>(async () =>
                await _userService.GetUserProfileAsync("invalid-id"));

            Assert.That(ex!.Message, Is.EqualTo("Потребителят не е открит"));
        }

        [Test]
        public async Task GetUserProfileAsync_WhenUserExists_ReturnsMappedUserProfileViewModel()
        {
            // Arrange
            var user = CreateSampleUser();
            var mockUsers = new List<ApplicationUser> { user }.BuildMock();

            _mockUserManager
                .Setup(m => m.Users)
                .Returns(mockUsers);

            // Act
            var result = await _userService.GetUserProfileAsync(user.Id);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(user.Id));
            Assert.That(result.Email, Is.EqualTo(user.Email));
            Assert.That(result.Name, Is.EqualTo(user.Name));
            Assert.That(result.ProfilePictureUrl, Is.EqualTo(user.ProfilePictureUrl));
            Assert.That(result.DateRegistered, Is.EqualTo(user.DateRegistered));
            Assert.That(result.Elixir, Is.EqualTo(user.Elixir));
            Assert.That(result.Rank, Is.EqualTo(user.Rank));
            Assert.That(result.RankImageUrl, Is.EqualTo("/img/ranks/titan.png"));
            Assert.That(result.Icons.Count(), Is.EqualTo(1));
            Assert.That(result.Reviews.Count(), Is.EqualTo(1));

            var note = result.Notes.First();
            Assert.That(note.Id, Is.EqualTo(1));
            Assert.That(note.Content, Is.EqualTo("Поздрави!"));
            Assert.That(note.SenderId, Is.EqualTo("sender-1"));
            Assert.That(note.ReceiverId, Is.EqualTo(user.Id));
            Assert.That(note.UserProfilePicture, Is.EqualTo("sender-pic.png"));
        }


        // DeleteUserAsync
        [Test]
        public void DeleteUserAsync_WhenUserDoesNotExist_ThrowsKeyNotFoundException()
        {
            // Arrange
            _mockUserManager
                .Setup(m => m.FindByIdAsync(It.IsAny<string>()))
                .ReturnsAsync((ApplicationUser?)null);

            // Act & Assert
            var ex = Assert.ThrowsAsync<KeyNotFoundException>(async () =>
                await _userService.DeleteUserAsync("invalid-id"));

            Assert.That(ex!.Message, Is.EqualTo("Потребителят не е открит"));
            _mockUserManager.Verify(m => m.UpdateAsync(It.IsAny<ApplicationUser>()), Times.Never);
        }

        [Test]
        public async Task DeleteUserAsync_WhenUserExists_MarksUserAsDeletedAndUpdates()
        {
            // Arrange
            var user = CreateSampleUser(isDeleted: false);
            _mockUserManager
                .Setup(m => m.FindByIdAsync(user.Id))
                .ReturnsAsync(user);

            // Act
            await _userService.DeleteUserAsync(user.Id);

            // Assert
            Assert.That(user.IsDeleted, Is.True);
            _mockUserManager.Verify(m => m.UpdateAsync(user), Times.Once);
        }


        // GetRankImage
        [Test]
        [TestCase(EnumUserElixirRank.Newbie, "/img/ranks/newbie.png")]
        [TestCase(EnumUserElixirRank.Scout, "/img/ranks/scout.png")]
        [TestCase(EnumUserElixirRank.Captain, "/img/ranks/captain.png")]
        [TestCase(EnumUserElixirRank.Titan, "/img/ranks/titan.png")]
        [TestCase(EnumUserElixirRank.Moderator, "/img/ranks/moderator.png")]
        [TestCase(EnumUserElixirRank.Admin, "/img/ranks/admin.png")]
        [TestCase((EnumUserElixirRank)999, "/img/ranks/flag.png")]
        public void GetRankImage_ReturnsExpectedImagePath(EnumUserElixirRank rank, string expectedPath)
        {
            // Act
            var result = _userService.GetRankImage(rank);

            // Assert
            Assert.That(result, Is.EqualTo(expectedPath));
        }


        // SetRankAsync
        [Test]
        public async Task SetRankAsync_WhenUserIsAdminEmail_ReturnsAdminRank()
        {
            // Arrange
            var adminUser = CreateSampleUser(id: "admin-1", email: "admin@icons.com", elixir: 50);
            _mockUserManager
                .Setup(m => m.FindByIdAsync(adminUser.Id))
                .ReturnsAsync(adminUser);

            // Act
            var result = await _userService.SetRankAsync(adminUser.Id, adminUser.Elixir);

            // Assert
            Assert.That(result, Is.EqualTo(EnumUserElixirRank.Admin));
        }

        [Test]
        [TestCase(0, EnumUserElixirRank.Newbie)]
        [TestCase(100, EnumUserElixirRank.Newbie)]
        [TestCase(101, EnumUserElixirRank.Scout)]
        [TestCase(600, EnumUserElixirRank.Scout)]
        [TestCase(601, EnumUserElixirRank.Captain)]
        [TestCase(1700, EnumUserElixirRank.Captain)]
        [TestCase(1701, EnumUserElixirRank.Titan)]
        [TestCase(3000, EnumUserElixirRank.Titan)]
        public async Task SetRankAsync_WhenElixirIsWithinStandardThresholds_ReturnsExpectedRank(
            int elixir,
            EnumUserElixirRank expectedRank)
        {
            // Arrange
            var user = CreateSampleUser(elixir: elixir);
            _mockUserManager
                .Setup(m => m.FindByIdAsync(user.Id))
                .ReturnsAsync(user);

            // Act
            var result = await _userService.SetRankAsync(user.Id, elixir);

            // Assert
            Assert.That(result, Is.EqualTo(expectedRank));
        }

        [Test]
        public async Task SetRankAsync_WhenElixirExceeds3000_PromotesUserAndReturnsModerator()
        {
            // Arrange
            var user = CreateSampleUser(elixir: 3001);
            _mockUserManager
                .Setup(m => m.FindByIdAsync(user.Id))
                .ReturnsAsync(user);

            _mockUserManager
                .Setup(m => m.IsInRoleAsync(user, Roles.Moderator))
                .ReturnsAsync(true);

            // Act
            var result = await _userService.SetRankAsync(user.Id, user.Elixir);

            // Assert
            Assert.That(result, Is.EqualTo(EnumUserElixirRank.Moderator));
            _mockUserManager.Verify(m => m.IsInRoleAsync(user, Roles.Moderator), Times.Once);
        }


        // UpdateRankAsync
        [Test]
        public async Task UpdateRankAsync_UpdatesUserRankAndCallsUpdateAsync()
        {
            // Arrange
            var user = CreateSampleUser(elixir: 700, rank: EnumUserElixirRank.Newbie);
            _mockUserManager
                .Setup(m => m.FindByIdAsync(user.Id))
                .ReturnsAsync(user);

            // Act
            await _userService.UpdateRankAsync(user);

            // Assert
            Assert.That(user.Rank, Is.EqualTo(EnumUserElixirRank.Captain));
            _mockUserManager.Verify(m => m.UpdateAsync(user), Times.Once);
        }


        // GetAllUsersAsync
        [Test]
        public async Task GetAllUsersAsync_WhenNoUsersExist_ReturnsEmptyCollection()
        {
            // Arrange
            var mockUsers = new List<ApplicationUser>().BuildMock();
            _mockUserManager
                .Setup(m => m.Users)
                .Returns(mockUsers);

            // Act
            var result = await _userService.GetAllUsersAsync();

            // Assert
            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task GetAllUsersAsync_FiltersOutDeletedUsersAndReturnsOrderedByRankDescWithRoles()
        {
            // Arrange
            var activeLowRank = CreateSampleUser(id: "u-1", rank: EnumUserElixirRank.Newbie, isDeleted: false);
            var activeHighRank = CreateSampleUser(id: "u-2", rank: EnumUserElixirRank.Titan, isDeleted: false);
            var deletedUser = CreateSampleUser(id: "u-3", rank: EnumUserElixirRank.Admin, isDeleted: true);

            var mockUsers = new List<ApplicationUser> { activeLowRank, activeHighRank, deletedUser }.BuildMock();

            _mockUserManager
                .Setup(m => m.Users)
                .Returns(mockUsers);

            _mockUserManager
                .Setup(m => m.GetRolesAsync(activeHighRank))
                .ReturnsAsync(new List<string> { "User" });

            _mockUserManager
                .Setup(m => m.GetRolesAsync(activeLowRank))
                .ReturnsAsync(new List<string>());

            // Act
            var result = (await _userService.GetAllUsersAsync()).ToList();

            // Assert
            Assert.That(result, Has.Count.EqualTo(2));
            Assert.That(result.Any(u => u.Id == "u-3"), Is.False);
            Assert.That(result[0].Id, Is.EqualTo("u-2"));
            Assert.That(result[0].Roles, Contains.Item("User"));
            Assert.That(result[1].Id, Is.EqualTo("u-1"));
            _mockUserManager.Verify(m => m.GetRolesAsync(deletedUser), Times.Never);
        }


        // PromoteUserAsync
        [Test]
        public async Task PromoteUserAsync_WhenUserDoesNotExist_ReturnsFalse()
        {
            // Arrange
            _mockUserManager
                .Setup(m => m.FindByIdAsync(It.IsAny<string>()))
                .ReturnsAsync((ApplicationUser?)null);

            // Act
            var result = await _userService.PromoteUserAsync("invalid-id");

            // Assert
            Assert.That(result, Is.False);
            _mockUserManager.Verify(m => m.AddToRoleAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()), Times.Never);
        }

        [Test]
        public async Task PromoteUserAsync_WhenUserIsAlreadyModerator_ReturnsTrueWithoutAddingRoleAgain()
        {
            // Arrange
            var user = CreateSampleUser();
            _mockUserManager
                .Setup(m => m.FindByIdAsync(user.Id))
                .ReturnsAsync(user);

            _mockUserManager
                .Setup(m => m.IsInRoleAsync(user, Roles.Moderator))
                .ReturnsAsync(true);

            // Act
            var result = await _userService.PromoteUserAsync(user.Id);

            // Assert
            Assert.That(result, Is.True);
            _mockUserManager.Verify(m => m.AddToRoleAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()), Times.Never);
        }

        [Test]
        public async Task PromoteUserAsync_WhenUserIsAdmin_ReturnsTrueWithoutAddingModeratorRole()
        {
            // Arrange
            var user = CreateSampleUser();
            _mockUserManager
                .Setup(m => m.FindByIdAsync(user.Id))
                .ReturnsAsync(user);

            _mockUserManager
                .Setup(m => m.IsInRoleAsync(user, Roles.Moderator))
                .ReturnsAsync(false);

            _mockUserManager
                .Setup(m => m.IsInRoleAsync(user, Roles.Admin))
                .ReturnsAsync(true);

            // Act
            var result = await _userService.PromoteUserAsync(user.Id);

            // Assert
            Assert.That(result, Is.True);
            _mockUserManager.Verify(m => m.AddToRoleAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()), Times.Never);
        }

        [Test]
        public async Task PromoteUserAsync_WhenUserIsRegularUser_AddsModeratorRoleIncreasesElixirAndUpdatesRank()
        {
            // Arrange
            var user = CreateSampleUser(elixir: 100, rank: EnumUserElixirRank.Newbie);
            _mockUserManager
                .Setup(m => m.FindByIdAsync(user.Id))
                .ReturnsAsync(user);

            _mockUserManager
                .SetupSequence(m => m.IsInRoleAsync(user, Roles.Moderator))
                .ReturnsAsync(false) // първо извикване в PromoteUserAsync
                .ReturnsAsync(true); // второ извикване през SetRankAsync -> PromoteUserAsync

            _mockUserManager
                .Setup(m => m.IsInRoleAsync(user, Roles.Admin))
                .ReturnsAsync(false);

            _mockUserManager
                .Setup(m => m.AddToRoleAsync(user, Roles.Moderator))
                .ReturnsAsync(IdentityResult.Success);

            // Act
            var result = await _userService.PromoteUserAsync(user.Id);

            // Assert
            Assert.That(result, Is.True);
            Assert.That(user.Elixir, Is.EqualTo(3101));
            Assert.That(user.Rank, Is.EqualTo(EnumUserElixirRank.Moderator));
            _mockUserManager.Verify(m => m.AddToRoleAsync(user, Roles.Moderator), Times.Once);
            _mockUserManager.Verify(m => m.UpdateAsync(user), Times.Once);
        }


        // DemoteUserAsync
        [Test]
        public async Task DemoteUserAsync_WhenUserDoesNotExist_ReturnsFalse()
        {
            // Arrange
            _mockUserManager
                .Setup(m => m.FindByIdAsync(It.IsAny<string>()))
                .ReturnsAsync((ApplicationUser?)null);

            // Act
            var result = await _userService.DemoteUserAsync("invalid-id");

            // Assert
            Assert.That(result, Is.False);
            _mockUserManager.Verify(m => m.RemoveFromRoleAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()), Times.Never);
        }

        [Test]
        public async Task DemoteUserAsync_WhenUserIsModeratorWithHighElixir_RemovesRoleResetsElixirAndUpdatesRank()
        {
            // Arrange
            var user = CreateSampleUser(elixir: 3500, rank: EnumUserElixirRank.Moderator);
            _mockUserManager
                .Setup(m => m.FindByIdAsync(user.Id))
                .ReturnsAsync(user);

            _mockUserManager
                .Setup(m => m.IsInRoleAsync(user, Roles.Moderator))
                .ReturnsAsync(true);

            // Act
            var result = await _userService.DemoteUserAsync(user.Id);

            // Assert
            Assert.That(result, Is.True);
            Assert.That(user.Elixir, Is.EqualTo(1));
            Assert.That(user.Rank, Is.EqualTo(EnumUserElixirRank.Newbie));
            _mockUserManager.Verify(m => m.RemoveFromRoleAsync(user, Roles.Moderator), Times.Once);
            _mockUserManager.Verify(m => m.UpdateAsync(user), Times.Once);
        }

        [Test]
        public async Task DemoteUserAsync_WhenUserIsNotModeratorAndElixirIsBelow3000_KeepsElixirAndUpdatesRank()
        {
            // Arrange
            var user = CreateSampleUser(elixir: 500, rank: EnumUserElixirRank.Scout);
            _mockUserManager
                .Setup(m => m.FindByIdAsync(user.Id))
                .ReturnsAsync(user);

            _mockUserManager
                .Setup(m => m.IsInRoleAsync(user, Roles.Moderator))
                .ReturnsAsync(false);

            // Act
            var result = await _userService.DemoteUserAsync(user.Id);

            // Assert
            Assert.That(result, Is.True);
            Assert.That(user.Elixir, Is.EqualTo(500));
            Assert.That(user.Rank, Is.EqualTo(EnumUserElixirRank.Scout));
            _mockUserManager.Verify(m => m.RemoveFromRoleAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()), Times.Never);
            _mockUserManager.Verify(m => m.UpdateAsync(user), Times.Once);
        }
    }
}
