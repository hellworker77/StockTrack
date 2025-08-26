using Application.Contracts.Data.General;
using Application.Contracts.Data.Shipment;
using Domain.Entities;
using Mapster;

namespace Application.Mappers;

public class ShipmentMapper: IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<ShipmentDocument, ShipmentDto>()
            .Map(dist => dist.Resources, src => src.ShipmentItems);

        config.ForType<ShipmentItem, DocumentResourceDto>()
            .AfterMapping((src, dest) =>
            {
                dest.ResourceName = src.Resource?.Name ?? "RESOURCE NOT PROVIDED";
                dest.UnitName =  src.Unit?.Name ?? "UNIT NOT PROVIDED";
                dest.DocumentId = src.ShipmentDocumentId;
            });

        config.ForType<ShipmentCreateUpdateDto, ShipmentDocument>()
            .Map(dist => dist.ShipmentItems, src => src.Resources);
        
        config.ForType<DocumentResourceCreateUpdateDto, ShipmentItem>();
        
        config.ForType<ShipmentDocument, SelectOptionDto>();
    }
}