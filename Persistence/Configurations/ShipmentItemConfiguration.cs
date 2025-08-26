using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations;

public class ShipmentItemConfiguration: IEntityTypeConfiguration<ShipmentItem>
{
    public void Configure(EntityTypeBuilder<ShipmentItem> builder)
    {
        builder
            .HasOne(x => x.Resource)
            .WithMany(x => x.ShipmentItems)
            .HasForeignKey(x => x.ResourceId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder
            .HasOne(x => x.Unit)
            .WithMany(x => x.ShipmentItems)
            .HasForeignKey(x => x.UnitId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder
            .HasOne(x => x.Unit)
            .WithMany(x => x.ShipmentItems)
            .HasForeignKey(x => x.UnitId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}