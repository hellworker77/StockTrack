using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using Shared.interfaces;


namespace Shared;

public static class PaginatedResultExtensions
{
    public static async Task<PaginatedResult<T>> ToPaginatedListAsync<T>(this IQueryable<T> source,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        pageNumber = pageNumber <= 0 ? 1 : pageNumber;
        pageSize = pageSize <= 0 ? 10 : pageSize;
        
        var count = await source.CountAsync(cancellationToken);
        
        var items = await source
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        
        return PaginatedResult<T>.Create(items, count, pageNumber, pageSize);
    }

    public static IPaginatedResult<TDestination> AdaptPaginated<TSource, TDestination>(
        this IPaginatedResult<TSource> source,
        IMapper mapper)
    {
        var items = mapper.Map<IReadOnlyCollection<TDestination>>(source.Items);
        
        return PaginatedResult<TDestination>.Create(items, source.TotalCount, source.CurrentPage, source.PageSize);
    }
}