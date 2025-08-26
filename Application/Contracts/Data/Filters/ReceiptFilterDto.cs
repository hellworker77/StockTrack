namespace Application.Contracts.Data.Filters;

public class ReceiptFilterDto
{
    public IReadOnlyCollection<Guid>? ReceiptIds { get; set; }
    
    public IReadOnlyCollection<Guid>? ResourceIds { get; set; }
    
    public IReadOnlyCollection<Guid>? UnitIds { get; set; }
    
    public DateTime? StartDate { get; set; }
    
    public DateTime? EndDate { get; set; }
}