using Application.Contracts.Feature;

namespace Application.Contracts.Data.Client;

public class ClientDto: ArchivableDto, IWithName
{
    public string Name { get; set; } = string.Empty;
   
    public string Address { get; set; } = string.Empty;
}