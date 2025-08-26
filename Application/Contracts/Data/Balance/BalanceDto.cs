namespace Application.Contracts.Data.Balance;

public class BalanceDto
{
    public int Amount { get; set; }
    
    public string ResourceName { get; set; } = string.Empty;
    
    public string UnitName { get; set; } = string.Empty;
    
    public Guid ResourceId { get; set; }
    
    public Guid UnitId { get; set; }
}