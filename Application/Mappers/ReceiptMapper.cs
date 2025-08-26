using Application.Contracts.Data.General;
using Application.Contracts.Data.Receipt;
using Domain.Entities;
using Mapster;

namespace Application.Mappers;

public class ReceiptMapper: IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<ReceiptDocument, ReceiptDto>()
            .Map(dist => dist.Resources, src => src.ReceiptItems);

        config.ForType<ReceiptItem, DocumentResourceDto>()
            .AfterMapping((src, dest) =>
            {
                dest.ResourceName = src.Resource?.Name ?? "RESOURCE NOT PROVIDED";
                dest.UnitName =  src.Unit?.Name ?? "UNIT NOT PROVIDED";
                dest.DocumentId = src.ReceiptDocumentId;
            });

        config.ForType<ReceiptCreateUpdateDto, ReceiptDocument>()
            .Map(dist=>dist.ReceiptItems, src=>src.Resources);

        config.ForType<DocumentResourceCreateUpdateDto, ReceiptItem>();

        config.ForType<ReceiptDocument, SelectOptionDto>();
    }
}