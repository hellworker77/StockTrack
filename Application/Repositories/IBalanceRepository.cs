using Domain.Entities;

namespace Application.Repositories;

public interface IBalanceRepository
{
    Task<Balance> GetOrCreateAsync(Guid resourceId,
        Guid unitId,
        CancellationToken cancellationToken);
}