using System.Reflection;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Persistence.Configurations;

namespace Persistence.Contexts;

public class StockTrackContext(DbContextOptions<StockTrackContext> options) : DbContext(options)
{
    public DbSet<Balance> Balances { get; set; }
 
    public DbSet<Client> Clients { get; set; }
    
    public DbSet<ReceiptDocument> ReceiptDocuments { get; set; }
    
    public DbSet<ReceiptItem> ReceiptItems { get; set; }
    
    public DbSet<Resource> Resources { get; set; }
    
    public DbSet<ShipmentDocument> ShipmentDocuments { get; set; }
    
    public DbSet<ShipmentItem> ShipmentItems { get; set; }
    
    public DbSet<Unit> Units { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BalanceConfiguration).Assembly);
    }
}