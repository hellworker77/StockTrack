using Application.Contracts.Data.Balance;
using Application.Contracts.Data.Filters;
using Shared.interfaces;

namespace Application.Services;

public interface IBalanceService
{
    Task<IPaginatedResult<BalanceDto>> GetPagedAsync(int pageNumber,
        int pageSize,
        BalanceFilterDto? filter,
        CancellationToken cancellationToken);
    
    Task<BalanceDto?> GetOrCreateByResourceAndUnitIdsAsync(Guid resourceId,
        Guid unitId,
        CancellationToken cancellationToken);
    
    Task<IReadOnlyCollection<BalanceDto>> GetBatchedAsync(IEnumerable<BalancePairId> pairIds,
        CancellationToken cancellationToken);
    
    Task ChangeAmountAsync(Guid resourceId,
        Guid unitId,
        int amount,
        CancellationToken cancellationToken);
}