namespace Application.Repositories.Contracts;

public interface INameExceptRepository<TEntity>
{
    Task<TEntity?> GetByNameExceptIdAsync(Guid id,
        string name,
        CancellationToken cancellationToken);
}