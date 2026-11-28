namespace icons.Core.DTO.Sources.Response
{
    public class GetSourceResponseData
    {
        public string Name
        {
            get; set;
        } = null!;

        public string SourceUrl
        {
            get; set;
        } = null!;

        public string UserId
        {
            get; set;
        } = null!;

        public int IconId
        {
            get; set;
        }
    }
}
