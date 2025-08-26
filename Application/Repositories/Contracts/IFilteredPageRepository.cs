using Shared.interfaces;

namespace Application.Repositories.Contracts;

public interface IFilteredPageRepository<TEntity, in TFilterDto>
{
    Task<IPaginatedResult<TEntity>> GetFilteredPage(int pageNumber,
        int pageSize,
        TFilterDto? filter,
        CancellationToken cancellationToken);
}