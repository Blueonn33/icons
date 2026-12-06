using AutoMapper;
using icons.Core.Contracts;
using icons.Core.DTO.Sources.Request;
using icons.Core.DTO.Sources.Response;
using icons.Core.Services;
using icons.Core.ViewModels.Icons;
using icons.Data.Common;
using icons.Data.Models;
using Moq;

namespace icons.Tests.Services
{
    [TestFixture]
    public class SourceServiceTests
    {
        private Mock<ISourceRepository> _mockSourceRepository;
        private Mock<IIconService> _mockIconService;
        private Mock<IMapper> _mockMapper;
        private SourceService _service;

        [SetUp]
        public void SetUp()
        {
            _mockSourceRepository = new Mock<ISourceRepository>();
            _mockIconService = new Mock<IIconService>();
            _mockMapper = new Mock<IMapper>();

            _service = new SourceService(
                _mockSourceRepository.Object,
                _mockIconService.Object,
                _mockMapper.Object);
        }

        // GetAllSourcesByIconIdAsync
        [Test]
        public void GetAllSourcesByIconIdAsync_WhenIconDoesNotExist_ThrowsKeyNotFoundException()
        {
            _mockIconService.Setup(s => s.GetIconByIdAsync(99))
                .ReturnsAsync((IconDetailsViewModel?)null);

            var ex = Assert.ThrowsAsync<KeyNotFoundException>(async () =>
                await _service.GetAllSourcesByIconIdAsync(99));

            Assert.That(ex!.Message, Is.EqualTo("Иконата не е открита"));
            _mockSourceRepository.Verify(r => r.GetAllSourcesByIconIdAsync(It.IsAny<int>()), Times.Never);
        }

        [Test]
        public async Task GetAllSourcesByIconIdAsync_WhenIconExists_ReturnsMappedSourcesResponse()
        {
            var iconId = 1;
            var iconModel = new IconDetailsViewModel { Id = iconId };
            var repoSources = new List<Source>
            {
                new Source { Id = 10, Name = "Wiki", SourceUrl = "https://wiki.test", IconId = iconId }
            };
            var mappedDtos = new List<GetSourceResponseData>
            {
                new GetSourceResponseData { Name = "Wiki", SourceUrl = "https://wiki.test" }
            };

            _mockIconService.Setup(s => s.GetIconByIdAsync(iconId)).ReturnsAsync(iconModel);
            _mockSourceRepository.Setup(r => r.GetAllSourcesByIconIdAsync(iconId)).ReturnsAsync(repoSources);
            _mockMapper.Setup(m => m.Map<IEnumerable<GetSourceResponseData>>(repoSources)).Returns(mappedDtos);

            var result = await _service.GetAllSourcesByIconIdAsync(iconId);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Sources, Is.EqualTo(mappedDtos));
            _mockSourceRepository.Verify(r => r.GetAllSourcesByIconIdAsync(iconId), Times.Once);
            _mockMapper.Verify(m => m.Map<IEnumerable<GetSourceResponseData>>(repoSources), Times.Once);
        }

        // AddSourceAsync
        [Test]
        public async Task AddSourceAsync_WhenValid_MapsAddsAndSavesSource()
        {
            var request = new AddSourceRequestData
            {
                Name = "Official Site",
                SourceUrl = "https://example.com",
                IconId = 2,
                UserId = "user-1"
            };
            var mappedSource = new Source
            {
                Name = "Official Site",
                SourceUrl = "https://example.com",
                IconId = 2,
                UserId = "user-1"
            };

            _mockMapper.Setup(m => m.Map<Source>(request)).Returns(mappedSource);

            await _service.AddSourceAsync(request);

            _mockMapper.Verify(m => m.Map<Source>(request), Times.Once);
            _mockSourceRepository.Verify(r => r.AddAsync(mappedSource), Times.Once);
            _mockSourceRepository.Verify(r => r.SaveAsync(), Times.Once);
        }
    }
}