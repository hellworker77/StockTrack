using Application.Contracts.Data.General;
using Application.Contracts.Data.Resource;
using Domain.Entities;
using Mapster;

namespace Application.Mappers;

public class ResourceMapper: IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<Resource, ResourceDto>().TwoWays();
        
        config.ForType<Resource, SelectOptionDto>();
    }
}