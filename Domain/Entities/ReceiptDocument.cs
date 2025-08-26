using Domain.Entities.Abstract;

namespace Domain.Entities;

public class ReceiptDocument: BaseEntity, INamedEntity
{
    public string Name { get; set; } = string.Empty;
    
    public DateTime Date { get; set; }
    
    public virtual ICollection<ReceiptItem> ReceiptItems { get; set; } = new List<ReceiptItem>();
}