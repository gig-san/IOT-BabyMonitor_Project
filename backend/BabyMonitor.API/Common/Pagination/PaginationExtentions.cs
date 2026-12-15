using Microsoft.EntityFrameworkCore;

namespace BabyMonitor.API.Common.Pagination
{
    public static class PaginationExtentions
    {
        public static async Task<PageResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> query,
        PageRequest request,
        CancellationToken cancellationToken)
        {
            var pageNumber = Math.Clamp(
                request.PageNumber, 1, int.MaxValue / 100);

            var pageSize = Math.Clamp(request.PageSize, 1, 100);

            var totalCount = await query
                .CountAsync(cancellationToken);

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return new PageResult<T>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }
    }
}
