namespace Domain.Entities.Abstract;

public abstract class ArchivableEntity: BaseEntity
{
    public bool IsArchived { get; set; }
}