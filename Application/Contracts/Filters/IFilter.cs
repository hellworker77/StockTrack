namespace Application.Contracts.Filters;

public interface IFilter<TEntity>
{
    IQueryable<TEntity> ApplyFilter(IQueryable<TEntity> query);
}