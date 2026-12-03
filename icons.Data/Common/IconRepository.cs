using icons.Data.Enums;
using icons.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace icons.Data.Common
{
    public class IconRepository(ApplicationDbContext context) : Repository<Icon>(context), IIconRepository
    {
        public async Task<IEnumerable<Icon>> GetAllIconsByUserIdAsync(string userId)
        {
            return await context.Icons
                .AsNoTracking()
                .Where(i => i.UserId == userId)
                .OrderByDescending(i => i.PublishedTime)
                .ThenBy(i => i.Title)
                .Take(20)
                .ToListAsync();
        }

        public IQueryable<Icon> GetAllIconsSortedQuery(EnumIconSortOptions sort, string? searchTerm)
        {
            var query = context.Icons
                .Include(i => i.User)
                .AsNoTracking()
                .Where(i => i.User.IsDeleted == false);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                string normalizedTerm = searchTerm.Trim().ToLower();
                query = query.Where(q => q.Title.ToLower().Contains(normalizedTerm));
            }

            return sort switch
            {
                EnumIconSortOptions.DateDesc => query.OrderByDescending(i => i.PublishedTime),
                EnumIconSortOptions.DateAsc => query.OrderBy(i => i.PublishedTime),
                EnumIconSortOptions.RatingDesc => query.OrderByDescending(i => i.AverageRating),
                EnumIconSortOptions.RatingAsc => query.OrderBy(i => i.AverageRating),
                _ => query
                    .OrderByDescending(i => i.PublishedTime)
                    .ThenBy(i => i.Title)
            };
        }

        public async Task<Icon?> GetIconWithReviewsByIdAsync(int id)
        {
            return await context.Icons
                .Include(i => i.Reviews)
                .Include(i => i.User)
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<int> GetIconsCountAsync()
        {
            return await context.Icons
                .Where(i => i.User.IsDeleted == false)
                .CountAsync();
        }

        public async Task<Icon?> GetIconWithSourcesAndReviewsByIdAsync(int id)
        {
            return await context.Icons
                .Include(i => i.Reviews)
                .Include(i => i.Sources)
                .Include(i => i.User)
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<IEnumerable<Icon>> GetTop3IconsAsync()
        {
            return await context.Icons
                .Include(i => i.User)
                .Where(i => i.User.IsDeleted == false)
                .AsNoTracking()
                .OrderByDescending(i => i.AverageRating)
                .Take(3)
                .ToListAsync();
        }
    }
}