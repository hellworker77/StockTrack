using Application.Contracts.Data.Filters;
using Application.Contracts.Data.General;
using Application.Contracts.Data.Shipment;
using Application.Services;
using Application.Services.Contracts;
using Domain.Contracts;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Shared.interfaces;

namespace StockTrack.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ShipmentController(
    IShipmentService shipmentService,
    ISelectOptionService<ShipmentDocument> shipmentOptionsService) : ControllerBase
{
    [HttpGet("paged")]
    public async Task<IPaginatedResult<ShipmentDto>> GetPagedAsync(int pageNumber,
        int pageSize,
        [FromQuery] ShipmentFilterDto? filter,
        CancellationToken cancellationToken)
        => await shipmentService.GetPagedAsync(pageNumber, pageSize, filter, cancellationToken);

    [HttpGet("options")]
    public async Task<IPaginatedResult<SelectOptionDto>> GetOptionsAsync(Guid? shipmentId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
        => await shipmentOptionsService.GetSelectOptionsPaginatedAsync(null, pageNumber, pageSize, FilterScope.Shipment,
            cancellationToken);

    [HttpPost]
    public async Task<Guid> CreateAsync([FromBody] ShipmentCreateUpdateDto dto,
        CancellationToken cancellationToken)
        => await shipmentService.CreateAsync(dto, cancellationToken);

    [HttpPut]
    public async Task UpdateAsync([FromBody] ShipmentCreateUpdateDto dto,
        CancellationToken cancellationToken)
        => await shipmentService.UpdateAsync(dto, cancellationToken);

    [HttpDelete]
    public async Task DeleteAsync(Guid id,
        CancellationToken cancellationToken)
        => await shipmentService.DeleteAsync(id, cancellationToken);

    [HttpPost("sign")]
    public async Task SignAsync(Guid id,
        CancellationToken cancellationToken)
        => await shipmentService.SignAsync(id, cancellationToken);

    [HttpPost("revoke")]
    public async Task RevokeAsync(Guid id,
        CancellationToken cancellationToken)
        => await shipmentService.RevokeAsync(id, cancellationToken);
}