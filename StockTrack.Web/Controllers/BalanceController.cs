using Application.Contracts.Data.Balance;
using Application.Contracts.Data.Filters;
using Application.Services;
using Microsoft.AspNetCore.Mvc;
using Shared.interfaces;

namespace StockTrack.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BalanceController(IBalanceService balanceService) : ControllerBase
{ 
    [HttpGet("paged")]
    public async Task<IPaginatedResult<BalanceDto>> GetPaged(int pageNumber,
        int pageSize,
        [FromQuery] BalanceFilterDto? filter,
        CancellationToken cancellationToken)
        => await balanceService.GetPagedAsync(pageNumber, pageSize, filter, cancellationToken);
    
    [HttpGet]
    public async Task<BalanceDto?> GetByResourceAndUnitIds(Guid resourceId,
        Guid unitId,
        CancellationToken cancellationToken)
        => await balanceService.GetOrCreateByResourceAndUnitIdsAsync(resourceId, unitId, cancellationToken);
    
    [HttpGet("batch")]
    public async Task<IEnumerable<BalanceDto>> GetBatchedAsync([FromQuery] IEnumerable<BalancePairId> pairIds,
        CancellationToken cancellationToken)
        => await balanceService.GetBatchedAsync(pairIds, cancellationToken);
}