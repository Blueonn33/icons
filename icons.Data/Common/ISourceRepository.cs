using icons.Data.Models;

namespace icons.Data.Common
{
    public interface ISourceRepository : IRepository<Source>
    {
        Task<IEnumerable<Source>> GetAllSourcesByIconIdAsync(int id);
    }
}
