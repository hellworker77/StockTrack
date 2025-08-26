namespace Application.Contracts.Filters;

public interface IFilterFactory<TEntity>
{
    IFilter<TEntity> Create(object dto);
}