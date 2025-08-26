namespace Application.Contracts.Feature;

public abstract class ArchivableDto: WithIdDto
{
    public bool IsArchived { get; set; }
}