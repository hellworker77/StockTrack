using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations;

public class BalanceConfiguration: IEntityTypeConfiguration<Balance>
{
    public void Configure(EntityTypeBuilder<Balance> builder)
    {
        builder
            .HasOne(c=>c.Resource)
            .WithMany(t=>t.Balances)
            .HasForeignKey(x=>x.ResourceId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}