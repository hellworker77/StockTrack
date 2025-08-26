using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations;

public class ShipmentDocumentConfiguration: IEntityTypeConfiguration<ShipmentDocument>
{
    public void Configure(EntityTypeBuilder<ShipmentDocument> builder)
    {
        builder
            .HasOne(x=>x.Client)
            .WithMany(x=>x.ShipmentDocuments)
            .HasForeignKey(x=>x.ClientId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}