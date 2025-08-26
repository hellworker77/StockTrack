using System.ComponentModel.DataAnnotations;
using Application.Contracts.Data.Filters;
using Application.Contracts.Data.General;
using Application.Contracts.Data.Shipment;
using Application.Repositories;
using Application.Repositories.Contracts;
using Application.Services;
using Application.Services.Contracts;
using Constants;
using Domain.Entities;
using MapsterMapper;
using Shared;
using Shared.interfaces;

namespace Infrastructure.Services;

public class ShipmentService(IFilteredPageRepository<ShipmentDocument, ShipmentFilterDto> filteredRepository,
    IRepository<ShipmentDocument> repository,
    IMapper mapper,
    ICanSaveService<ShipmentCreateUpdateDto> canSaveService,
    IRepository<Resource> resourceRepository,
    IRepository<Unit> unitRepository,
    IRepository<Client> clientRepository,
    IBalanceService balanceService): IShipmentService
{
    public async Task<IPaginatedResult<ShipmentDto>> GetPagedAsync(int pageNumber,
        int pageSize,
        ShipmentFilterDto? filter,
        CancellationToken cancellationToken)
    {
        var entityPaged = await filteredRepository
            .GetFilteredPage(pageNumber, pageSize, filter, cancellationToken);

        return entityPaged.AdaptPaginated<ShipmentDocument, ShipmentDto>(mapper);
    }

    public async Task DeleteAsync(Guid id,
        CancellationToken cancellationToken)
    {
        var entity = await repository.GetByIdAsync(id, cancellationToken);
        
        ValidateCanChange(entity);
        
        await repository.DeleteAsync(entity, cancellationToken);
    }
    
    public async Task<Guid> CreateAsync(ShipmentCreateUpdateDto dto,
        CancellationToken cancellationToken)
    {
        await ValidateHaveNotAccessibleArchived(dto, cancellationToken);
        await LocalValidateAsync(dto, cancellationToken);
        
        var entity = mapper.Map<ShipmentDocument>(dto);

        return await repository.CreateAsync(entity, cancellationToken);
    }

    public async Task UpdateAsync(ShipmentCreateUpdateDto dto,
        CancellationToken cancellationToken)
    {
        var entity = await repository.GetByIdAsync(dto.Id, cancellationToken);

        dto.IsSigned = entity.IsSigned;
        
        ValidateCanChange(entity);
        await LocalValidateAsync(dto, cancellationToken);
        
        await ValidateHaveNotAccessibleArchived(dto, cancellationToken);
        
        mapper.Map(dto, entity);

        await repository.UpdateAsync(entity, cancellationToken);
    }

    public async Task SignAsync(Guid id,
        CancellationToken cancellationToken)
    {
        var document = await repository.GetByIdAsync(id, cancellationToken);

        if (document.IsSigned)
            throw new ValidationException("Документ уже подписан");

        await ValidateCanSignAsync(document, cancellationToken);
        
        foreach (var item in document.ShipmentItems)
        {
            await balanceService.ChangeAmountAsync(item.ResourceId, item.UnitId, -item.Amount, cancellationToken);
        }

        document.IsSigned = true;
        await repository.UpdateAsync(document, cancellationToken);
    }

    public async Task RevokeAsync(Guid id,
        CancellationToken cancellationToken)
    {
        var document = await repository.GetByIdAsync(id, cancellationToken);

        if (!document.IsSigned)
            throw new ValidationException("Документ не подписан");
        
        foreach (var item in document.ShipmentItems)
        {
            await balanceService.ChangeAmountAsync(item.ResourceId, item.UnitId, item.Amount, cancellationToken);
        }

        document.IsSigned = false;
        await repository.UpdateAsync(document, cancellationToken);
    }

    private async Task ValidateHaveNotAccessibleArchived(
        ShipmentCreateUpdateDto dto,
        CancellationToken cancellationToken)
    {
        ShipmentDocument? document = null;

        try
        {
            document = await repository.GetByIdAsync(dto.Id, cancellationToken);
        }
        catch (Exception)
        {
            // При создании
        }
        
        var unitIdsInDocument = document?.ShipmentItems
            .Select(r => r.UnitId)
            .Distinct()
            .ToList();

        foreach (var res in dto.Resources)
        {
            var unit = await unitRepository.GetByIdAsync(res.UnitId, cancellationToken);

            if (unit.IsArchived && (!unitIdsInDocument?.Contains(unit.Id) ?? false))
            {
                throw new ValidationException(
                    "Выбранная единица измерения заархивирована, но не присутствует в документе");
            }
        }
        
        var resourceIdsInDocument = document?.ShipmentItems
            .Select(r => r.ResourceId)
            .Distinct()
            .ToList();

        foreach (var res in dto.Resources)
        {
            var resource = await resourceRepository.GetByIdAsync(res.ResourceId, cancellationToken);

            if (resource.IsArchived && (!resourceIdsInDocument?.Contains(resource.Id) ?? false))
            {
                throw new ValidationException(
                    "Выбранный ресурс заархивирован, но не присутствует в документе");
            }
        }
        
        var clientIdInDocument = document?.ClientId;

        var client = await clientRepository.GetByIdAsync(dto.ClientId, cancellationToken);

        if (client.IsArchived && (!clientIdInDocument?.Equals(dto.ClientId) ?? true))
        {
            throw new ValidationException(
                "Выбранный клиент заархивирован, но не присутствует в документе");
        }
    }
    
    private void ValidateCanChange(ShipmentDocument document)
    {
        if (document.IsSigned)
        {
            throw new ValidationException("Невозможно изменить подписанный документ");
        }
    }
    
    private async Task ValidateCanSignAsync(ShipmentDocument document,
        CancellationToken cancellationToken)
    {
        var groupedItems = document.ShipmentItems
            .GroupBy(x => new { x.ResourceId, x.UnitId })
            .Select(g => new
            {
                ResourceId = g.Key.ResourceId,
                UnitId = g.Key.UnitId,
                TotalAmount = g.Sum(i => i.Amount),
                ResourceName = g.First().Resource?.Name,
                UnitName = g.First().Unit?.Name
            });

        foreach (var item in groupedItems)
        {
            var balance = await balanceService.GetOrCreateByResourceAndUnitIdsAsync(
                item.ResourceId, item.UnitId, cancellationToken);

            if (balance.Amount < item.TotalAmount)
            {
                throw new ValidationException(
                    $"Недостаточно ресурса {item.ResourceName} в единицах {item.UnitName} для подписания.");
            }
        }
    }
    
    private async Task LocalValidateAsync(ShipmentCreateUpdateDto dto,
        CancellationToken cancellationToken)
    {
        var canSave = await canSaveService.CanSaveAsync(dto, cancellationToken);

        if (!canSave)
        {
            throw new ValidationException(dto.GenerateCanNotSaveErrorMessage());
        }
    }
}