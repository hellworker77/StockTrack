using Shared.interfaces;

namespace Application.Services.Contracts;

public interface IArchivableCrudService<TDto, TEntity>
{
    Task<IPaginatedResult<TDto>> GetPagedAsync(int pageNumber,
        int pageSize,
        bool isArchived,
        CancellationToken cancellationToken);
    
    Task<Guid> CreateAsync(TDto dto,
        CancellationToken cancellationToken);
    
    Task ChangeIsArchivedAsync(Guid id,
        bool isArchived,
        CancellationToken cancellationToken);
    
    Task UpdateAsync(TDto dto,
        CancellationToken cancellationToken);
    
    Task DeleteAsync(Guid id,
        CancellationToken cancellationToken);
}