using Application.Contracts.Feature;

namespace Application.Contracts.Data.General;

public class SelectOptionDto: WithIdDto, IWithName
{
    public string Name { get; set; }
}