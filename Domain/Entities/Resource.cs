using Domain.Contracts;
using Domain.Entities.Abstract;

namespace Domain.Entities;

public class Resource : ArchivableEntity, INamedEntity, IHasCollection
{
   public string Name { get; set; } = string.Empty;
   
   public virtual ICollection<ReceiptItem> ReceiptItems { get; set; } = new List<ReceiptItem>();
   
   public virtual ICollection<Balance> Balances { get; set; } = new List<Balance>();
   
   public virtual ICollection<ShipmentItem> ShipmentItems { get; set; } = new List<ShipmentItem>();
   
   public bool HasRelatedEntities()
   {
      return ReceiptItems.Any() || Balances.Any() || ShipmentItems.Any();
   }
}