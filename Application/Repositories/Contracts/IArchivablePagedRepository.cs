using Shared.interfaces;

namespace Application.Repositories.Contracts;

public interface IArchivablePagedRepository<TEntity>
{
    Task<IPaginatedResult<TEntity>> GetPagedAsync(
        int pageNumber,
        int pageSize,
        bool isArchived,
        CancellationToken cancellationToken);
}