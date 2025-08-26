using Application.Contracts.Feature;

namespace Application.Contracts.Data.Resource;

public class ResourceDto: ArchivableDto, IWithName
{
    public string Name { get; set; } = string.Empty;
}