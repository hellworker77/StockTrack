using Application.Contracts.Data.General;
using Application.Repositories;
using Application.Services.Contracts;
using Constants;
using Domain.Contracts;
using Domain.Entities.Abstract;
using MapsterMapper;
using Shared;
using Shared.interfaces;

namespace Infrastructure.Services.Contracts;

public class SelectOptionService<TEntity>(IRepository<TEntity> repository,
    IMapper mapper)
    : ISelectOptionService<TEntity>
    where TEntity : BaseEntity, INamedEntity
{
    public async Task<IPaginatedResult<SelectOptionDto>> GetSelectOptionsPaginatedAsync(Guid? id,
        int pageNumber,
        int pageSize,
        FilterScope scope,
        CancellationToken cancellationToken)
    {
        var filter = typeof(TEntity).GenerateFilter<TEntity>(scope, id);
        
        var snapshot = await repository.GetPagedAsync(
            pageNumber, pageSize, filter, cancellationToken);

        return snapshot.AdaptPaginated<TEntity, SelectOptionDto>(mapper);
    }
}