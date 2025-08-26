using Application.Repositories.Contracts;
using Domain.Entities.Abstract;
using Microsoft.EntityFrameworkCore;
using Persistence.Contexts;
using Shared;
using Shared.interfaces;

namespace Persistence.Repositories.Contracts;

public class ArchivablePagedRepository<TEntity>(
    StockTrackContext dbContext
    ): IArchivablePagedRepository<TEntity>
    where TEntity : ArchivableEntity
{
    public async Task<IPaginatedResult<TEntity>> GetPagedAsync(int pageNumber,
        int pageSize,
        bool isArchived,
        CancellationToken cancellationToken)
        => await dbContext.Set<TEntity>()
            .AsNoTracking()
            .Where(x => x.IsArchived == isArchived)
            .OrderBy(x => x.Order)
            .ToPaginatedListAsync<TEntity>(pageNumber, pageSize, cancellationToken);
}