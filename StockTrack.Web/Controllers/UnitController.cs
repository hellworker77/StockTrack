using Application.Contracts.Data.General;
using Application.Contracts.Data.Resource;
using Application.Contracts.Data.Unit;
using Application.Services;
using Application.Services.Contracts;
using Domain.Contracts;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Shared.interfaces;

namespace StockTrack.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UnitController(
    IArchivableCrudService<UnitDto, Unit> archivableCrudService,
    ISelectOptionService<Unit> unitOptionsService) : ControllerBase
{
    [HttpGet("paged/{isArchived:bool}")]
    public async Task<IPaginatedResult<UnitDto>> GetPagedAsync(int pageNumber,
        int pageSize,
        bool isArchived,
        CancellationToken cancellationToken)
        => await archivableCrudService.GetPagedAsync(pageNumber, pageSize, isArchived, cancellationToken);

    [HttpGet("options/balance")]
    public async Task<IPaginatedResult<SelectOptionDto>> GetBalancesIncludedAsync(int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
        => await unitOptionsService.GetSelectOptionsPaginatedAsync(null, pageNumber, pageSize, FilterScope.UnitBalance,
            cancellationToken);

    [HttpGet("options/receipt")]
    public async Task<IPaginatedResult<SelectOptionDto>> GetReceiptItemsIncludedAsync(Guid? receiptId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
        => await unitOptionsService.GetSelectOptionsPaginatedAsync(receiptId, pageNumber, pageSize, FilterScope.UnitReceipt,
            cancellationToken);

    [HttpGet("options/shipment")]
    public async Task<IPaginatedResult<SelectOptionDto>> GetShipmentItemsIncludedAsync(Guid? shipmentId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
        => await unitOptionsService.GetSelectOptionsPaginatedAsync(shipmentId, pageNumber, pageSize, FilterScope.UnitShipment,
            cancellationToken);

    [HttpPut("changeIsArchived")]
    public async Task ChangeIsArchivedAsync(Guid id,
        bool isArchived,
        CancellationToken cancellationToken)
        => await archivableCrudService.ChangeIsArchivedAsync(id, isArchived, cancellationToken);

    [HttpPut]
    public async Task UpdateAsync(UnitDto unit,
        CancellationToken cancellationToken)
        => await archivableCrudService.UpdateAsync(unit, cancellationToken);

    [HttpPost]
    public async Task<Guid> CreateAsync(UnitDto unit,
        CancellationToken cancellationToken)
        => await archivableCrudService.CreateAsync(unit, cancellationToken);

    [HttpDelete]
    public async Task DeleteAsync(Guid id,
        CancellationToken cancellationToken)
        => await archivableCrudService.DeleteAsync(id, cancellationToken);
}