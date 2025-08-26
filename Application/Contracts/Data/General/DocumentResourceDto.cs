using Application.Contracts.Feature;

namespace Application.Contracts.Data.General;

public class DocumentResourceDto: WithIdDto
{
    public Guid DocumentId { get; set; }
    
    public string ResourceName { get; set; } = string.Empty;
    
    public Guid ResourceId { get; set; }
    
    public string UnitName { get; set; } = string.Empty;
    
    public Guid UnitId { get; set; }
    
    public int Amount { get; set; }
}