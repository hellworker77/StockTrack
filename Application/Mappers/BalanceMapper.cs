using Application.Contracts.Data.Balance;
using Domain.Entities;
using Mapster;

namespace Application.Mappers;

public class BalanceMapper: IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<Balance, BalanceDto>()
            .AfterMapping((src, dest) =>
            {
                dest.ResourceName = src.Resource?.Name ?? "RESOURCE NOT PROVIDED";
                dest.UnitName = src.Unit?.Name ?? "UNIT NOT PROVIDED";
            });
    }
}