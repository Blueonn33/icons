using AutoMapper;
using icons.Core.Contracts;
using icons.Core.Mappings;
using icons.Core.Services;
using icons.Data.Common;
using icons.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace icons.Tests.Services
{
    [TestFixture]
    public class ReviewServiceTests
    {
        private Mock<IReviewRepository> _reviewRepository;
        private Mock<IIconRepository> _iconRepository;
        private ReviewService _reviewService;
        private Mock<IUserService> _mockUserService;
        private Mock<UserManager<ApplicationUser>> _mockUserManager;
        private IMapper _mapper;

        [SetUp]
        public void SetUp()
        {
            _reviewRepository = new Mock<IReviewRepository>();
            _iconRepository = new Mock<IIconRepository>();

            _mockUserService = new Mock<IUserService>();
            var userStoreMock = new Mock<IUserStore<ApplicationUser>>();
            _mockUserManager = new Mock<UserManager<ApplicationUser>>(
                userStoreMock.Object, null!, null!, null!, null!, null!, null!, null!, null!);

            var mapperConfig = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<LeaderboardProfile>();
            }, NullLoggerFactory.Instance);

            _mapper = mapperConfig.CreateMapper();

            _reviewService = new ReviewService(
                _reviewRepository.Object,
                _iconRepository.Object,
                _mockUserService.Object,
                _mockUserManager.Object,
                _mapper);
        }
    }
}
