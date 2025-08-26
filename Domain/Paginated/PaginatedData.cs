using Domain.Entities.Abstract;

namespace Domain.Paginated;

public class PaginatedData<T> where T : BaseEntity
{
    public IReadOnlyCollection<T> Items { get; set; }
    
    public bool HasNextPage { get; set; }
    
    public bool PageIndex { get; set; }
    
    public int PageSize { get; set; }
    
    public int PageCount { get; set; }
}