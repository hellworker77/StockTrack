using Application.Repositories.Contracts;
using Domain.Entities.Abstract;
using Microsoft.EntityFrameworkCore;
using Persistence.Contexts;

namespace Persistence.Repositories.Contracts;

public class NameExceptRepository<TEntity>(StockTrackContext dbContext
    ): INameExceptRepository<TEntity>
    where TEntity : BaseEntity, INamedEntity
{
    public async Task<TEntity?> GetByNameExceptIdAsync(Guid id,
        string name,
        CancellationToken cancellationToken)
        => await dbContext.Set<TEntity>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x=> x.Id != id && x.Name.ToLower().Equals(name.ToLower()), cancellationToken);
}