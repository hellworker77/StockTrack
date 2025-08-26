using Application.Contracts.Data.Filters;
 using Application.Contracts.Data.General;
 using Application.Contracts.Data.Receipt;
 using Application.Services;
 using Application.Services.Contracts;
 using Domain.Contracts;
 using Domain.Entities;
 using Microsoft.AspNetCore.Mvc;
 using Shared.interfaces;
 
 namespace StockTrack.Web.Controllers;
 
 [ApiController]
 [Route("api/[controller]")]
 public class ReceiptController(
     IReceiptService receiptService,
     ISelectOptionService<ReceiptDocument> receiptOptionsService) : ControllerBase
 {
     [HttpGet("paged")]
     public async Task<IPaginatedResult<ReceiptDto>> GetPagedAsync(int pageNumber,
         int pageSize,
         [FromQuery] ReceiptFilterDto? filter,
         CancellationToken cancellationToken)
         => await receiptService.GetPagedAsync(pageNumber, pageSize, filter, cancellationToken);
 
     [HttpGet("options")]
     public async Task<IPaginatedResult<SelectOptionDto>> GetOptionsAsync(int pageNumber,
         int pageSize,
         CancellationToken cancellationToken)
         => await receiptOptionsService.GetSelectOptionsPaginatedAsync(null, pageNumber, pageSize, FilterScope.Receipt,
             cancellationToken);
 
     [HttpPost]
     public async Task<Guid> CreateAsync([FromBody] ReceiptCreateUpdateDto dto,
         CancellationToken cancellationToken)
         => await receiptService.CreateAsync(dto, cancellationToken);
 
     [HttpPut]
     public async Task UpdateAsync([FromBody] ReceiptCreateUpdateDto dto,
         CancellationToken cancellationToken)
         => await receiptService.UpdateAsync(dto, cancellationToken);
 
     [HttpDelete]
     public async Task DeleteAsync(Guid id,
         CancellationToken cancellationToken)
         => await receiptService.DeleteAsync(id, cancellationToken);
 }