using Domain.Contracts;
using Domain.Entities.Abstract;

namespace Domain.Entities;

public class Client: ArchivableEntity, INamedEntity, IHasCollection
{
   public string Name { get; set; } = string.Empty;
   
   public string Address { get; set; } = string.Empty;

   public virtual ICollection<ShipmentDocument> ShipmentDocuments { get; set; } = new List<ShipmentDocument>();
   
   public bool HasRelatedEntities()
   {
      return ShipmentDocuments.Any();
   }
}