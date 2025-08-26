using Domain.Entities.Abstract;

namespace Domain.Entities;

public class ShipmentItem: BaseEntity
{
    public int Amount { get; set; }
    
    public Guid ResourceId { get; set; }
    
    public virtual Resource? Resource { get; set; }
    
    public Guid UnitId { get; set; }
    
    public virtual Unit? Unit { get; set; }
    
    public Guid ShipmentDocumentId { get; set; }
    
    public virtual ShipmentDocument? ShipmentDocument { get; set; }
}