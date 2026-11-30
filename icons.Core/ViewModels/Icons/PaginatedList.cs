using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using static icons.Data.Constants.ValidationConstants;

namespace icons.Core.ViewModels.Icons
{
    public class PaginatedList<T> : List<T>
    {
        [Range(IconPageNumberMin, 50)]
        public int PageIndex
        {
            get; private set;
        }

        public int TotalPages
        {
            get; private set;
        }

        public PaginatedList(List<T> items, int count, int pageIndex, int pageSize)
        {
            PageIndex = pageIndex;
            TotalPages = (int)Math.Ceiling(count / (double)pageSize);

            this.AddRange(items);
        }

        public bool HasPreviousPage => PageIndex > 1;
        public bool HasNextPage => PageIndex < TotalPages;

        public static async Task<PaginatedList<T>> CreateAsync(IQueryable<T> source, int pageIndex, int pageSize)
        {
            var count = await source.CountAsync();
            var totalPages = (int)Math.Ceiling(count / (double)pageSize);

            if (pageIndex < IconPageNumberMin)
            {
                pageIndex = IconPageNumberMin;
            }
            else if (totalPages > 0 && pageIndex > totalPages)
            {
                pageIndex = totalPages;
            }

            var items = await source.Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PaginatedList<T>(items, count, pageIndex, pageSize);
        }
    }
}
