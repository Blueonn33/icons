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

        public async Task<IEnumerable<Icon>> GetAllIconsSortedAsync(EnumIconSortOptions sort)
        {
            var query = context.Icons
                .Include(i => i.User)
                .AsNoTracking()
                .Where(i => i.User.IsDeleted == false);

            return sort switch
            {
                EnumIconSortOptions.DateDesc => await query.OrderByDescending(i => i.PublishedTime)
                    .Take(20)
                    .ToListAsync(),
                EnumIconSortOptions.DateAsc => await query.OrderBy(i => i.PublishedTime)
                    .Take(20)
                    .ToListAsync(),
                EnumIconSortOptions.RatingDesc => await query.OrderByDescending(i => i.AverageRating)
                    .Take(20)
                    .ToListAsync(),
                EnumIconSortOptions.RatingAsc => await query.OrderBy(i => i.AverageRating)
                    .Take(20)
                    .ToListAsync(),
                _ => await query
                    .OrderByDescending(i => i.PublishedTime)
                    .ThenBy(i => i.Title)
                    .Take(20)
                    .ToListAsync()
            };
        }

        public async Task<Icon?> GetIconWithReviewsByIdAsync(int id)
        {
            return await context.Icons
                .Include(i => i.Reviews)
                .Include(i => i.User)
                .FirstOrDefaultAsync(i => i.Id == id);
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