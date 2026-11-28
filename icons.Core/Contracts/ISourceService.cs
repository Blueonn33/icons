using icons.Core.DTO.Sources.Request;
using icons.Core.DTO.Sources.Response;

namespace icons.Core.Contracts
{
    public interface ISourceService
    {
        Task<GetAllSourcesResponseData> GetAllSourcesByIconIdAsync(int id);

        Task AddSourceAsync(AddSourceRequestData requestData);
    }
}
