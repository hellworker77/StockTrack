using Application.Contracts.Feature;

namespace Application.Contracts.Data.General;

public class DocumentResourceCreateUpdateDto: WithIdDto
{
    /// <summary>
    /// DocumentId is used as ReceiptDocumentId or ShipmentDocumentId
    /// </summary>
    public Guid DocumentId { get; set; }
    
    public Guid ResourceId { get; set; }
    
    public Guid UnitId { get; set; }
    
    public int Amount { get; set; }
}