namespace Application.Contracts.Data.Filters;

public class ShipmentFilterDto
{
    public IReadOnlyCollection<Guid>? ShipmentIds { get; set; }
    
    public IReadOnlyCollection<Guid>? ClientIds { get; set; }
    
    public IReadOnlyCollection<Guid>? ResourceIds { get; set; }
    
    public IReadOnlyCollection<Guid>? UnitIds { get; set; }
    
    public DateTime? StartDate { get; set; }
    
    public DateTime? EndDate { get; set; }
}