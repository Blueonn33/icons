namespace icons.Core.DTO.Sources.Request
{
    public class AddSourceRequestData
    {
        public string Name
        {
            get; set;
        } = null!;

        public string SourceUrl
        {
            get; set;
        } = null!;

        public int IconId
        {
            get; set;
        }

        public string UserId
        {
            get; set;
        } = null!;
    }
}
