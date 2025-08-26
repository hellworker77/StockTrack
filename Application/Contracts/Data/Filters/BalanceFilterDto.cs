namespace Application.Contracts.Data.Filters;

public class BalanceFilterDto
{
    public IReadOnlyCollection<Guid>? ResourceIds { get; set; }
    
    public IReadOnlyCollection<Guid>? UnitIds { get; set; }
}