using Microsoft.EntityFrameworkCore;

namespace ProjectApp.Api.Common;

public static class QueryableExtensions
{
    public static async Task<PagedResponse<T>> ToPagedResponseAsync<T>(
        this IQueryable<T> query, PaginationParameters paginationParameters, 
        CancellationToken cancellationToken)
    {
        var totalCount = await query.CountAsync(cancellationToken);
        
        var items = await query
            .Skip((paginationParameters.PageNumber - 1) * paginationParameters.PageSize)
            .Take(paginationParameters.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResponse<T>(items, totalCount, paginationParameters.PageNumber, paginationParameters.PageSize);
    }
}
