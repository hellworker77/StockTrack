using Application.Contracts.Data.Client;
using Application.Contracts.Data.General;
using Application.Services;
using Application.Services.Contracts;
using Domain.Contracts;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Shared.interfaces;

namespace StockTrack.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientController(IArchivableCrudService<ClientDto, Client> archivableCrudService,
    ISelectOptionService<Client> clientOptionsService): ControllerBase
{
    [HttpGet("paged/{isArchived:bool}")]
    public async Task<IPaginatedResult<ClientDto>> GetPagedAsync(int pageNumber,
        int pageSize,
        bool isArchived,
        CancellationToken cancellationToken)
        => await archivableCrudService.GetPagedAsync(pageNumber, pageSize, isArchived, cancellationToken);
    
    [HttpGet("options")]
    public async Task<IPaginatedResult<SelectOptionDto>> GetOptionsAsync(Guid? id,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
        => await clientOptionsService.GetSelectOptionsPaginatedAsync(id, pageNumber, pageSize, FilterScope.Client, cancellationToken);

    [HttpPut("changeIsArchived")]
    public async Task ChangeIsArchivedAsync(Guid id,
        bool isArchived,
        CancellationToken cancellationToken)
        => await archivableCrudService.ChangeIsArchivedAsync(id, isArchived, cancellationToken);
    
    [HttpPut]
    public async Task UpdateAsync(ClientDto client,
        CancellationToken cancellationToken)
        => await archivableCrudService.UpdateAsync(client, cancellationToken);

    [HttpPost]
    public async Task<Guid> CreateAsync(ClientDto client,
        CancellationToken cancellationToken)
        => await archivableCrudService.CreateAsync(client, cancellationToken);

    [HttpDelete]
    public async Task DeleteAsync(Guid id,
        CancellationToken cancellationToken)
        => await archivableCrudService.DeleteAsync(id, cancellationToken);
}