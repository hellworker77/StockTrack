namespace Domain.Entities.Abstract;

public abstract class BaseEntity
{
    public Guid Id { get; set; }
    
    public ulong Order { get; set; }
}