using AutoMapper;
using icons.Core.DTO.Sources.Request;
using icons.Core.DTO.Sources.Response;
using icons.Data.Models;

namespace icons.Core.Mappings
{
    public class SourceProfile : Profile
    {
        public SourceProfile()
        {
            CreateMap<Source, GetSourceResponseData>();
            CreateMap<AddSourceRequestData, Source>();
        }
    }
}
