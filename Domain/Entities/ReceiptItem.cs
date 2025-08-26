using Domain.Entities.Abstract;

namespace Domain.Entities;

public class ReceiptItem: BaseEntity
{
    public int Amount { get; set; }
    
    public Guid ReceiptDocumentId { get; set; }
    
    public virtual ReceiptDocument? ReceiptDocument { get; set; }
    
    public Guid ResourceId { get; set; }
    
    public virtual Resource? Resource { get; set; }
    
    public Guid UnitId { get; set; }
    
    public virtual Unit? Unit { get; set; }
}