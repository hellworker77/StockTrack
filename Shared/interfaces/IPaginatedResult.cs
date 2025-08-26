namespace Shared.interfaces;

public interface IPaginatedResult<out T>
{
    IReadOnlyCollection<T> Items { get; }
    
    int CurrentPage { get; }

    int TotalPages { get; }
    
    int TotalCount { get; }
    
    int PageSize { get; }
    
    bool HasPreviousPage => CurrentPage > 1;
    
    bool HasNextPage => CurrentPage < TotalPages;
}