using Application.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Persistence.Contexts;

namespace Persistence.Repositories;

public class BalanceRepository(StockTrackContext dbContext) : IBalanceRepository
{
    public async Task<Balance?> GetOrCreateAsync(Guid resourceId,
        Guid unitId,
        CancellationToken cancellationToken)
    {
        var entity =  await dbContext.Set<Balance>()
            .FirstOrDefaultAsync(b => b.ResourceId == resourceId && b.UnitId == unitId, cancellationToken);

        if (entity is null)
        {
            entity = new Balance
            {
                Amount = 0,
                ResourceId = resourceId,
                UnitId = unitId
            };
            
            await dbContext.Set<Balance>().AddAsync(entity, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        
        return entity;
    }
}