using Application.Contracts.Feature;
using Application.Repositories.Contracts;
using Application.Services.Contracts;

namespace Infrastructure.Services.Contracts;

public class CanSaveService<TDto, TEntity>(INameExceptRepository<TEntity> repository) : ICanSaveService<TDto>
where TDto : WithIdDto, IWithName
{
    public async Task<bool> CanSaveAsync(TDto dto, CancellationToken cancellationToken)
        => await repository.GetByNameExceptIdAsync(dto.Id, dto.Name, cancellationToken) == null;
}