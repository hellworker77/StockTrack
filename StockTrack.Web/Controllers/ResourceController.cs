using Application.Contracts.Data.General;
using Application.Contracts.Data.Resource;
using Application.Services.Contracts;
using Domain.Contracts;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Shared.interfaces;

namespace StockTrack.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ResourceController(
    IArchivableCrudService<ResourceDto, Resource> archivableCrudService,
    ISelectOptionService<Resource> resourceOptionsService) : ControllerBase
{
    [HttpGet("paged/{isArchived:bool}")]
    public async Task<IPaginatedResult<ResourceDto>> GetPagedAsync(int pageNumber,
        int pageSize,
        bool isArchived,
        CancellationToken cancellationToken)
        => await archivableCrudService.GetPagedAsync(pageNumber, pageSize, isArchived, cancellationToken);

    [HttpGet("options/balance")]
    public async Task<IPaginatedResult<SelectOptionDto>> GetBalanceOptionsAsync(int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
        => await resourceOptionsService.GetSelectOptionsPaginatedAsync(null, pageNumber, pageSize,
            FilterScope.ResourceBalance, cancellationToken);

    [HttpGet("options/receipt")]
    public async Task<IPaginatedResult<SelectOptionDto>> GetReceiptOptionsAsync(Guid? receiptId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
        => await resourceOptionsService.GetSelectOptionsPaginatedAsync(receiptId, pageNumber, pageSize,
            FilterScope.ResourceReceipt, cancellationToken);

    [HttpGet("options/shipment")]
    public async Task<IPaginatedResult<SelectOptionDto>> GetShipmentOptionsAsync(Guid? shipmentId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
        => await resourceOptionsService.GetSelectOptionsPaginatedAsync(shipmentId, pageNumber, pageSize,
            FilterScope.ResourceShipment, cancellationToken);

    [HttpPut("changeIsArchived")]
    public async Task ChangeIsArchivedAsync(Guid id,
        bool isArchived,
        CancellationToken cancellationToken)
        => await archivableCrudService.ChangeIsArchivedAsync(id, isArchived, cancellationToken);

    [HttpPut]
    public async Task UpdateAsync(ResourceDto resource,
        CancellationToken cancellationToken)
        => await archivableCrudService.UpdateAsync(resource, cancellationToken);

    [HttpPost]
    public async Task<Guid> CreateAsync(ResourceDto resource,
        CancellationToken cancellationToken)
        => await archivableCrudService.CreateAsync(resource, cancellationToken);

    [HttpDelete]
    public async Task DeleteAsync(Guid id,
        CancellationToken cancellationToken)
        => await archivableCrudService.DeleteAsync(id, cancellationToken);
}