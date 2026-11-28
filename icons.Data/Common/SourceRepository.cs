using icons.Data.Models;

namespace icons.Data.Common
{
    public class SourceRepository(ApplicationDbContext context) : Repository<Source>(context), ISourceRepository
    {

    }
}
