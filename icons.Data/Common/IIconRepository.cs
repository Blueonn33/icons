using icons.Data.Enums;
using icons.Data.Models;

namespace icons.Data.Common
{
    public interface IIconRepository : IRepository<Icon>
    {
        IQueryable<Icon> GetAllIconsSortedQuery(EnumIconSortOptions sort, string? searchTerm);
        Task<IEnumerable<Icon>> GetAllIconsByUserIdAsync(string userId);
        Task<IEnumerable<Icon>> GetTop3IconsAsync();
        Task<Icon?> GetIconWithSourcesAndReviewsByIdAsync(int id);
        Task<Icon?> GetIconWithReviewsByIdAsync(int id);
        Task<int> GetIconsCountAsync();
    }
}
