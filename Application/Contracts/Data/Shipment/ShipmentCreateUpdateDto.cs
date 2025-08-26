using System.Text.Json.Serialization;
using Application.Contracts.Data.General;
using Application.Contracts.Feature;

namespace Application.Contracts.Data.Shipment;

public class ShipmentCreateUpdateDto: WithIdDto, IWithName
{
    [JsonPropertyName("number")]
    public string Name { get; set; } = string.Empty;
    
    public DateTime Date { get; set; }
    
    public Guid ClientId { get; set; }
    
    public bool IsSigned { get; set; }
    
    public IReadOnlyCollection<DocumentResourceCreateUpdateDto> Resources { get; set; } = new List<DocumentResourceCreateUpdateDto>();
}