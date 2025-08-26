using Application.Contracts.Filters;
using Application.Repositories.Contracts;
using Domain.Entities.Abstract;
using Microsoft.EntityFrameworkCore;
using Persistence.Contexts;
using Shared;
using Shared.interfaces;

namespace Persistence.Repositories.Contracts;

public class FilteredPageRepository<TEntity, TFilterDto> (
    StockTrackContext dbContext,
    IFilterFactory<TEntity> filterFactory
    ): IFilteredPageRepository<TEntity,TFilterDto>
    where TEntity: BaseEntity
    where TFilterDto: class
{
    public async Task<IPaginatedResult<TEntity>> GetFilteredPage(int pageNumber,
        int pageSize,
        TFilterDto? filter,
        CancellationToken cancellationToken)
    {
        var query = dbContext.Set<TEntity>()
            .AsNoTracking()
            .AsQueryable();

        if (filter is not null)
        {
            query = filterFactory.Create(filter).ApplyFilter(query);
        }

        return await query
            .OrderBy(x => x.Order)
            .ToPaginatedListAsync(pageNumber, pageSize, cancellationToken);
    }
            
}