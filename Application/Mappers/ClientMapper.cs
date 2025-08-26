using Application.Contracts.Data.Client;
using Application.Contracts.Data.General;
using Domain.Entities;
using Mapster;

namespace Application.Mappers;

public class ClientMapper: IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<Client, ClientDto>().TwoWays();
        
        config.ForType<Client, SelectOptionDto>();
    }
}