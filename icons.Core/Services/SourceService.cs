using AutoMapper;
using icons.Core.Contracts;
using icons.Core.DTO.Sources.Request;
using icons.Core.DTO.Sources.Response;
using icons.Data.Common;
using icons.Data.Models;

namespace icons.Core.Services
{
    public class SourceService(
        ISourceRepository _sourceRepository,
        IIconService _iconService,
        IMapper _mapper) : ISourceService
    {
        public async Task<GetAllSourcesResponseData> GetAllSourcesByIconIdAsync(int id)
        {
            var icon = await _iconService.GetIconByIdAsync(id);

            if (icon == null)
            {
                throw new KeyNotFoundException($"Иконата не е открита");
            }

            var sources = await _sourceRepository.GetAllSourcesByIconIdAsync(id);
            var sourcesDto = _mapper.Map<IEnumerable<GetSourceResponseData>>(sources);

            GetAllSourcesResponseData allSources = new GetAllSourcesResponseData()
            {
                Sources = sourcesDto
            };

            return allSources;
        }

        public async Task AddSourceAsync(AddSourceRequestData requestData)
        {
            var source = _mapper.Map<Source>(requestData);

            await _sourceRepository.AddAsync(source);
            await _sourceRepository.SaveAsync();
        }
    }
}
