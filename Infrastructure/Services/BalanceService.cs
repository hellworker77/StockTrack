using Application.Contracts.Data.Balance;
using Application.Contracts.Data.Filters;
using Application.Repositories;
using Application.Repositories.Contracts;
using Application.Services;
using Domain.Entities;
using MapsterMapper;
using Shared;
using Shared.interfaces;

namespace Infrastructure.Services;

public class BalanceService(IBalanceRepository balanceRepository,
    IRepository<Balance> repository,
    IFilteredPageRepository<Balance, BalanceFilterDto> filteredRepository,
    IMapper mapper): IBalanceService
{
    public async Task<IPaginatedResult<BalanceDto>> GetPagedAsync(int pageNumber,
        int pageSize,
        BalanceFilterDto? filter,
        CancellationToken cancellationToken)
    {
        var entities = await filteredRepository.GetFilteredPage(pageNumber, pageSize, filter, cancellationToken);

        return entities.AdaptPaginated<Balance, BalanceDto>(mapper);
    }
    
    public async Task<BalanceDto> GetOrCreateByResourceAndUnitIdsAsync(Guid resourceId,
        Guid unitId,
        CancellationToken cancellationToken)
    {
        var entity = await balanceRepository.GetOrCreateAsync(resourceId, unitId, cancellationToken);
        
        return mapper.Map<BalanceDto>(entity);
    }

    public async Task<IReadOnlyCollection<BalanceDto>> GetBatchedAsync(IEnumerable<BalancePairId> pairIds,
        CancellationToken cancellationToken)
    {
        var list = new List<BalanceDto>();
        
        foreach (var pairId in pairIds)
        {
            var balance = await GetOrCreateByResourceAndUnitIdsAsync(pairId.resourceId, pairId.unitId, cancellationToken);
            list.Add(balance);
        }

        return list;
    }
    
    public async Task ChangeAmountAsync(Guid resourceId,
        Guid unitId,
        int amount,
        CancellationToken cancellationToken)
    {
        var entity = await balanceRepository.GetOrCreateAsync(resourceId, unitId, cancellationToken);
        
        entity.Amount += amount;
        
        await repository.UpdateAsync(entity, cancellationToken);
    }
}