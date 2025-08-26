using System.ComponentModel.DataAnnotations;
using Application.Contracts.Data.Filters;
using Application.Contracts.Data.Receipt;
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

public class ReceiptService(IFilteredPageRepository<ReceiptDocument, ReceiptFilterDto> filteredRepository,
    IRepository<ReceiptDocument> repository,
    IMapper mapper,
    ICanSaveService<ReceiptCreateUpdateDto> canSaveService,
    IRepository<Resource> resourceRepository,
    IRepository<Unit> unitRepository,
    IBalanceService balanceService): IReceiptService
{
    public async Task<IPaginatedResult<ReceiptDto>> GetPagedAsync(int pageNumber,
        int pageSize,
        ReceiptFilterDto? filter,
        CancellationToken cancellationToken)
    {
        var entityPaged = await filteredRepository
            .GetFilteredPage(pageNumber, pageSize, filter, cancellationToken);

        return entityPaged.AdaptPaginated<ReceiptDocument, ReceiptDto>(mapper);
    }
    
    public async Task DeleteAsync(Guid id,
        CancellationToken cancellationToken)
    {
        var entity = await repository.GetByIdAsync(id, cancellationToken);
        
        await LocalDeletePossibilityValidateAsync(entity, cancellationToken);

        foreach (var receiptItem in entity.ReceiptItems)
        {
            await balanceService.ChangeAmountAsync(
                receiptItem.ResourceId, receiptItem.UnitId, -receiptItem.Amount, cancellationToken);
        }
        
        await repository.DeleteAsync(entity, cancellationToken);
    }

    public async Task<Guid> CreateAsync(ReceiptCreateUpdateDto dto,
        CancellationToken cancellationToken)
    {
        await ValidateHaveNotAccessibleArchived(dto, cancellationToken);

        await LocalValidateAsync(dto, cancellationToken);
        
        foreach (var resource in dto.Resources)
        {
            await balanceService.ChangeAmountAsync(resource.ResourceId, resource.UnitId, resource.Amount, cancellationToken);
        }
        
        var entity = mapper.Map<ReceiptDocument>(dto);

        return await repository.CreateAsync(entity, cancellationToken);
    }

    public async Task UpdateAsync(ReceiptCreateUpdateDto dto,
        CancellationToken cancellationToken)
    {
        await LocalUpdatePossibilityValidateAsync(dto, cancellationToken);
        await ValidateHaveNotAccessibleArchived(dto, cancellationToken);
        await LocalValidateAsync(dto, cancellationToken);
        
        var entity = await repository.GetByIdAsync(dto.Id, cancellationToken);

        var oldItems = entity.ReceiptItems.ToList();
        var newItems = dto.Resources;
        
        var allKeys = oldItems
            .Select(i => (i.ResourceId, i.UnitId))
            .Union(newItems.Select(i => (i.ResourceId, i.UnitId)))
            .Distinct();

        foreach (var key in allKeys)
        {
            var oldAmount = oldItems
                .Where(i => i.ResourceId == key.ResourceId && i.UnitId == key.UnitId)
                .Sum(i => i.Amount);

            var newAmount = newItems
                .Where(i => i.ResourceId == key.ResourceId && i.UnitId == key.UnitId)
                .Sum(i => i.Amount);

            var diff = newAmount - oldAmount;
            if (diff != 0)
            {
                await balanceService.ChangeAmountAsync(key.ResourceId, key.UnitId, diff, cancellationToken);
            }
        }
        
        mapper.Map(dto, entity);

        await repository.UpdateAsync(entity, cancellationToken);
    }

    private async Task ValidateHaveNotAccessibleArchived(
        ReceiptCreateUpdateDto dto,
        CancellationToken cancellationToken)
    {
        ReceiptDocument? document = null;

        try
        {
            document = await repository.GetByIdAsync(dto.Id, cancellationToken);
        }
        catch (Exception)
        {
            // При создании
        }

        var unitIdsInDocument = document?.ReceiptItems
            .Select(r => r.UnitId)
            .Distinct()
            .ToList();

        foreach (var res in dto.Resources)
        {
            var unit = await unitRepository.GetByIdAsync(res.UnitId, cancellationToken);
            if (unit.IsArchived && (!unitIdsInDocument?.Contains(unit.Id) ?? false))
            {
                throw new ValidationException("Выбранная единица измерения заархивирована, но не присутствует в документе");
            }
        }

        var resourceIdsInDocument = document?.ReceiptItems
            .Select(r => r.ResourceId)
            .Distinct()
            .ToList();

        foreach (var res in dto.Resources)
        {
            var resource = await resourceRepository.GetByIdAsync(res.ResourceId, cancellationToken);
            if (resource.IsArchived && (!resourceIdsInDocument?.Contains(resource.Id) ?? false))
            {
                throw new ValidationException("Выбранный ресурс заархивирован, но не присутствует в документе");
            }
        }
    }
    
    private async Task LocalDeletePossibilityValidateAsync(ReceiptDocument document,
             CancellationToken cancellationToken)
         {
             foreach (var receiptItem in document.ReceiptItems)
             {
                 var balance = await balanceService.GetOrCreateByResourceAndUnitIdsAsync(
                     receiptItem.ResourceId, receiptItem.UnitId, cancellationToken);
                 
                 if(balance.Amount < receiptItem.Amount)
                 {
                     throw new ValidationException(
                         $"Невозможно удалить документ, так как остаток по ресурсу {receiptItem.Resource.Name} " +
                         $"в единицах измерения {receiptItem.Unit.Name} меньше, чем количество в документе.");
                 }
             }
         }
         
    private async Task LocalUpdatePossibilityValidateAsync(ReceiptCreateUpdateDto dto,
        CancellationToken cancellationToken)
    {
        var entity = await repository.GetByIdAsync(dto.Id, cancellationToken);

        var oldItems = entity.ReceiptItems.ToList();
        var newItems = dto.Resources;

        var allKeys = oldItems
            .Select(i => (i.ResourceId, i.UnitId))
            .Union(newItems.Select(i => (i.ResourceId, i.UnitId)))
            .Distinct();

        foreach (var key in allKeys)
        {
            var oldAmount = oldItems
                .Where(i => i.ResourceId == key.ResourceId && i.UnitId == key.UnitId)
                .Sum(i => i.Amount);

            var newAmount = newItems
                .Where(i => i.ResourceId == key.ResourceId && i.UnitId == key.UnitId)
                .Sum(i => i.Amount);

            var diff = newAmount - oldAmount;

            var balance = await balanceService.GetOrCreateByResourceAndUnitIdsAsync(
                key.ResourceId, key.UnitId, cancellationToken);

            if (balance.Amount + diff < 0)
            {
                throw new ValidationException(
                    $"Недостаточно ресурса {balance.ResourceName} в единицах {balance.UnitName} для обновления документа.");
            }
        }
    }
    
    private async Task LocalValidateAsync(ReceiptCreateUpdateDto dto,
        CancellationToken cancellationToken)
    {
        var canSave = await canSaveService.CanSaveAsync(dto, cancellationToken);

        if (!canSave)
        {
            throw new ValidationException(dto.GenerateCanNotSaveErrorMessage());
        }
    }
}