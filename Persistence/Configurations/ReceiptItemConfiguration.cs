using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations;

public class ReceiptItemConfiguration: IEntityTypeConfiguration<ReceiptItem>
{
    public void Configure(EntityTypeBuilder<ReceiptItem> builder)
    {
        builder
            .HasOne(x => x.ReceiptDocument)
            .WithMany(x => x.ReceiptItems)
            .HasForeignKey(x => x.ReceiptDocumentId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder
            .HasOne(x => x.Resource)
            .WithMany(x => x.ReceiptItems)
            .HasForeignKey(x => x.ResourceId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder
            .HasOne(x => x.Unit)
            .WithMany(x => x.ReceiptItems)
            .HasForeignKey(x => x.UnitId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}