using icons.Core.ViewModels.Reviews;
using icons.Core.ViewModels.Sources;

namespace icons.Core.ViewModels.Icons
{
    public class IconDetailsViewModel
    {
        public int Id
        {
            get; set;
        }

        public string ImageUrl
        {
            get; set;
        } = null!;

        public string Title
        {
            get; set;
        } = null!;

        public string? Description
        {
            get; set;
        }

        public double AverageRating
        {
            get; set;
        }

        public string Username
        {
            get; set;
        } = null!;

        public string UserProfilePictureUrl
        {
            get; set;
        } = null!;

        public string UserId
        {
            get; set;
        } = null!;

        public ReviewsAllViewModel Reviews
        {
            get; set;
        } = null!;

        public AllSourcesViewModel Sources
        {
            get; set;
        } = null!;
    }
}
