namespace icons.Core.DTO.Sources.Response
{
    public class GetAllSourcesResponseData
    {
        public IEnumerable<GetSourceResponseData> Sources { get; set; } = new List<GetSourceResponseData>();
    }
}
