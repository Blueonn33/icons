using AutoMapper;
using icons.Controllers;
using icons.Core.Contracts;
using icons.Core.DTO.Leaderboard.Response;
using icons.Core.ViewModels.Leaderboard;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;

namespace icons.Tests.Controllers
{
    [TestFixture]
    public class LeaderboardControllerTests
    {
        private Mock<ILeaderboardService> _mockLeaderboardService;
        private Mock<IMapper> _mockMapper;
        private LeaderboardController _controller;

        [SetUp]
        public void SetUp()
        {
            _mockLeaderboardService = new Mock<ILeaderboardService>();
            _mockMapper = new Mock<IMapper>();

            _controller = new LeaderboardController(
                _mockLeaderboardService.Object,
                _mockMapper.Object);

            var httpContext = new DefaultHttpContext();
            _controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
            _controller.TempData = new TempDataDictionary(httpContext, Mock.Of<ITempDataProvider>());
        }

        [TearDown]
        public void TearDown()
        {
            _controller?.Dispose();
        }

        [Test]
        public async Task Index_WhenCalled_MapsUsersAndReturnsViewWithModel()
        {
            var sourceUsers = new List<GetUserLeaderboardResponseData>
            {
                new GetUserLeaderboardResponseData()
            };

            var serviceResponse = new GetAllUsersLeaderboardResponseData()
            {
                Users = sourceUsers
            };

            var mappedUsers = new List<UserLeaderboardViewModel>
            {
                new UserLeaderboardViewModel()
            };

            _mockLeaderboardService
                .Setup(s => s.GetAllUsersAsync())
                .ReturnsAsync(serviceResponse);

            _mockMapper
                .Setup(m => m.Map<IEnumerable<UserLeaderboardViewModel>>(sourceUsers))
                .Returns(mappedUsers);

            var result = await _controller.Index() as ViewResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ViewName, Is.Null);

            var model = result.Model as AllUsersLeaderboardViewModel;
            Assert.That(model, Is.Not.Null);
            Assert.That(model!.Users, Is.EqualTo(mappedUsers));

            _mockLeaderboardService.Verify(s => s.GetAllUsersAsync(), Times.Once);
            _mockMapper.Verify(m => m.Map<IEnumerable<UserLeaderboardViewModel>>(sourceUsers), Times.Once);
        }
    }
}