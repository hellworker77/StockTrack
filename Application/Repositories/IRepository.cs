using Shared.interfaces;

namespace Application.Repositories;

public interface IRepository<TEntity>
{
    Task<TEntity> GetByIdAsync(Guid id,
        CancellationToken cancellationToken);
    
    Task<IPaginatedResult<TEntity>> GetPagedAsync(int pageNumber,
        int pageSize,
        Func<IQueryable<TEntity>, IQueryable<TEntity>>? filter,
        CancellationToken cancellationToken);
    
    Task UpdateAsync(TEntity item,
        CancellationToken cancellationToken);
    
    Task DeleteAsync(TEntity item,
        CancellationToken cancellationToken);
    
    Task<Guid> CreateAsync(TEntity item,
        CancellationToken cancellationToken);
}