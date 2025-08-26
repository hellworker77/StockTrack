using Application.Contracts.Data.Filters;
using Application.Contracts.Data.General;
using Application.Contracts.Data.Receipt;
using Shared.interfaces;

namespace Application.Services;

public interface IReceiptService
{
    Task<IPaginatedResult<ReceiptDto>> GetPagedAsync(int pageNumber,
        int pageSize,
        ReceiptFilterDto? filter,
        CancellationToken cancellationToken);
    
    Task DeleteAsync(Guid id,
        CancellationToken cancellationToken);
    
    Task<Guid> CreateAsync(ReceiptCreateUpdateDto dto,
        CancellationToken cancellationToken);
    
    Task UpdateAsync(ReceiptCreateUpdateDto dto,
        CancellationToken cancellationToken);
    
}