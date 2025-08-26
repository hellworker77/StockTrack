using System.Text.Json.Serialization;
using Application.Contracts.Data.General;
using Application.Contracts.Feature;

namespace Application.Contracts.Data.Shipment;

public class ShipmentDto: WithIdDto, IWithName
{
    [JsonPropertyName("number")]
    public string Name { get; set; } = string.Empty;
    
    public DateTime Date { get; set; }
    
    public string ClientName { get; set; } = string.Empty;
    
    public Guid ClientId { get; set; }
    
    public bool IsSigned { get; set; }
    
    public IReadOnlyCollection<DocumentResourceDto> Resources { get; set; } = new List<DocumentResourceDto>();
}