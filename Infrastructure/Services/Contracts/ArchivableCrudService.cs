using System.ComponentModel.DataAnnotations;
using Application.Contracts.Feature;
using Application.Repositories;
using Application.Repositories.Contracts;
using Application.Services.Contracts;
using Constants;
using Domain.Contracts;
using Domain.Entities.Abstract;
using MapsterMapper;
using Shared;
using Shared.interfaces;

namespace Infrastructure.Services.Contracts;

public class ArchivableCrudService<TEntity, TDto, TRepository>(
    TRepository archivableRepository,
    IRepository<TEntity> repository,
    IMapper mapper,
    ICanSaveService<TDto> canSaveService) : IArchivableCrudService<TDto, TEntity>
    where TEntity : ArchivableEntity, IHasCollection
    where TDto : WithIdDto, IWithName
    where TRepository : IArchivablePagedRepository<TEntity> 
{
    public async Task<IPaginatedResult<TDto>> GetPagedAsync(int pageNumber,
        int pageSize,
        bool isArchived,
        CancellationToken cancellationToken)
    {
        var entityPaged = await archivableRepository
            .GetPagedAsync(pageNumber, pageSize, isArchived, cancellationToken);

        return entityPaged.AdaptPaginated<TEntity, TDto>(mapper);
    }

    public async Task<Guid> CreateAsync(TDto dto,
        CancellationToken cancellationToken)
    {
        await LocalValidateAsync(dto, cancellationToken);
        
        var entity = mapper.Map<TEntity>(dto);

        return await repository.CreateAsync(entity, cancellationToken);
    }

    public async Task ChangeIsArchivedAsync(Guid id,
        bool isArchived,
        CancellationToken cancellationToken)
    {
        var entity = await repository.GetByIdAsync(id, cancellationToken);

        entity.IsArchived = isArchived;

        await repository.UpdateAsync(entity, cancellationToken);
    }

    public async Task UpdateAsync(TDto dto,
        CancellationToken cancellationToken)
    {
        await LocalValidateAsync(dto, cancellationToken);
        
        var entity = await repository.GetByIdAsync(dto.Id, cancellationToken);

        mapper.Map(dto, entity);

        await repository.UpdateAsync(entity, cancellationToken);
    }

    public async Task DeleteAsync(Guid id,
        CancellationToken cancellationToken)
    {
        var entity = await repository.GetByIdAsync(id, cancellationToken);
        
        if (entity.HasRelatedEntities())
        {
            throw new ValidationException(entity.GenerateDeleteArchivableErrorMessage());
        }

        await repository.DeleteAsync(entity, cancellationToken);
    }
    
    private async Task LocalValidateAsync(TDto dto,
        CancellationToken cancellationToken)
    {
        var canSave = await canSaveService.CanSaveAsync(dto, cancellationToken);

        if (!canSave)
        {
            throw new ValidationException(dto.GenerateCanNotSaveErrorMessage());
        }
    }
}