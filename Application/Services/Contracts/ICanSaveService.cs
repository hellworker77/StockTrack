namespace Application.Services.Contracts;

public interface ICanSaveService<in TDto>
{
    Task<bool> CanSaveAsync(TDto dto,
        CancellationToken cancellationToken);
}