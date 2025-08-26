using Domain.Entities.Abstract;

namespace Domain.Entities;

public class ShipmentDocument: BaseEntity, INamedEntity
{
    public string Name { get; set; } = string.Empty;
    
    public DateTime Date { get; set; }
    
    public bool IsSigned { get; set; }
    
    public Guid ClientId { get; set; }
    
    public virtual Client? Client { get; set; }
    
    public virtual ICollection<ShipmentItem> ShipmentItems { get; set; } = new List<ShipmentItem>();
}