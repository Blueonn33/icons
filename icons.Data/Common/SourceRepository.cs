using icons.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace icons.Data.Common
{
    public class SourceRepository(ApplicationDbContext context) : Repository<Source>(context), ISourceRepository
    {
        public async Task<IEnumerable<Source>> GetAllSourcesByIconIdAsync(int id)
        {
            return await context.Sources
                .Where(s => s.IconId == id)
                .OrderBy(s => s.Name)
                .Take(5)
                .ToListAsync();
        }
    }
}
