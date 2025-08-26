using Shared.interfaces;

namespace Shared;

public class PaginatedResult<T> : IPaginatedResult<T>
{
    public IReadOnlyCollection<T> Items { get; }

    public int CurrentPage { get; }

    public int TotalPages { get; }

    public int TotalCount { get; }

    public int PageSize { get; }
    
    private PaginatedResult(IReadOnlyCollection<T> items,
        int count = 0,
        int pageNumber = 1,
        int pageSize = 10)
    {
        Items = items;
        CurrentPage = pageNumber;
        PageSize = pageSize;
        TotalPages = (int)Math.Ceiling(count / (double)pageSize);
        TotalCount = count;
    }

    public static PaginatedResult<T> Create(IReadOnlyCollection<T> items,
        int count,
        int pageNumber,
        int pageSize)
        => new (items, count, pageNumber, pageSize);
}