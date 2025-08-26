using Application.Contracts.Data.General;
using Domain.Contracts;
using Shared.interfaces;

namespace Application.Services.Contracts;

public interface ISelectOptionService<TEntity>
{
    Task<IPaginatedResult<SelectOptionDto>> GetSelectOptionsPaginatedAsync(Guid? id,
        int pageNumber,
        int pageSize,
        FilterScope scope,
        CancellationToken cancellationToken);
}