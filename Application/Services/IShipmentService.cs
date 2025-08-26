using Application.Contracts.Data.Filters;
using Application.Contracts.Data.General;
using Application.Contracts.Data.Shipment;
using Shared.interfaces;

namespace Application.Services;

public interface IShipmentService
{
    Task<IPaginatedResult<ShipmentDto>> GetPagedAsync(int pageNumber,
        int pageSize,
        ShipmentFilterDto? filter,
        CancellationToken cancellationToken);
    
    Task DeleteAsync(Guid id,
        CancellationToken cancellationToken);

    Task<Guid> CreateAsync(ShipmentCreateUpdateDto dto,
        CancellationToken cancellationToken);

    Task UpdateAsync(ShipmentCreateUpdateDto dto,
        CancellationToken cancellationToken);
    
    Task SignAsync(Guid id,
        CancellationToken cancellationToken);
    
    Task RevokeAsync(Guid id,
        CancellationToken cancellationToken);
}