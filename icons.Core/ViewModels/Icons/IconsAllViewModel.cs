using icons.Data.Enums;

namespace icons.Core.ViewModels.Icons
{
    public class IconsAllViewModel
    {
        public PaginatedList<IconViewModel> GetAllIcons { get; set; } = null!;

        public EnumIconSortOptions Sort
        {
            get; set;
        }

        public string? SearchTerm
        {
            get; set;
        }
    }
}
