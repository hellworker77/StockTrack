using Application.Repositories;
using Domain.Entities.Abstract;
using Microsoft.EntityFrameworkCore;
using Persistence.Contexts;
using Shared;
using Shared.interfaces;

namespace Persistence.Repositories;

public class Repository<TEntity>(StockTrackContext dbContext) : 
    IRepository<TEntity> 
    where TEntity : BaseEntity
{
    public async Task<TEntity> GetByIdAsync(Guid id,
        CancellationToken cancellationToken)
    {
        var query = dbContext.Set<TEntity>().AsQueryable();

        var entityType = dbContext.Model.FindEntityType(typeof(TEntity));
        var navigations = entityType.GetNavigations();

        foreach (var navigation in navigations)
        {
            query = query.Include(navigation.Name);
        }

        var entity = await query.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (entity == null)
            throw new KeyNotFoundException($"{typeof(TEntity).Name} с id {id} не найден.");

        return entity;
    }

    public async Task<IPaginatedResult<TEntity>> GetPagedAsync(int pageNumber,
        int pageSize,
        Func<IQueryable<TEntity>, IQueryable<TEntity>>? filter,
        CancellationToken cancellationToken)
    {
        var query = dbContext.Set<TEntity>().AsQueryable();
        
        var entityType = dbContext.Model.FindEntityType(typeof(TEntity));
        var navigations = entityType.GetNavigations();

        foreach (var navigation in navigations)
        {
            query = query.Include(navigation.Name);
        }

        if (filter != null)
        {
            query = filter(query);
        }
        
        return await query
            .ToPaginatedListAsync<TEntity>(pageNumber, pageSize, cancellationToken);
    }

    public async Task UpdateAsync(TEntity item,
        CancellationToken cancellationToken)
    {
        dbContext.Entry(item).CurrentValues.SetValues(item);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(TEntity item,
        CancellationToken cancellationToken)
    {
        dbContext.Entry(item).State = EntityState.Deleted;
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<Guid> CreateAsync(TEntity item,
        CancellationToken cancellationToken)
    {
        item.Id = Guid.NewGuid();
        
        await dbContext.Set<TEntity>().AddAsync(item, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return item.Id;
    }
}