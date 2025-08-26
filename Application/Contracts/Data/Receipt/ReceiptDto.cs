using System.Text.Json.Serialization;
using Application.Contracts.Data.General;
using Application.Contracts.Feature;

namespace Application.Contracts.Data.Receipt;

public class ReceiptDto: WithIdDto, IWithName
{
    [JsonPropertyName("number")]
    public string Name { get; set; } = string.Empty;
    
    public DateTime Date { get; set; }
    
    public IReadOnlyCollection<DocumentResourceDto> Resources { get; set; } = new List<DocumentResourceDto>();
}