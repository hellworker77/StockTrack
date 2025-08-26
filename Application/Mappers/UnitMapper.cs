using Application.Contracts.Data.General;
using Application.Contracts.Data.Unit;
using Domain.Entities;
using Mapster;

namespace Application.Mappers;

public class UnitMapper: IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<Unit, UnitDto>().TwoWays();
        
        config.ForType<Unit, SelectOptionDto>();
    }
}