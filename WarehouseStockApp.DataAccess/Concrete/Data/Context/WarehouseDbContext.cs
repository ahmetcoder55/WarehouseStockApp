using Microsoft.EntityFrameworkCore;
using WarehouseStockApp.Entities.Models;

namespace WarehouseStockApp.DataAccess.Data.Context;

public class WarehouseDbContext : DbContext
{
    public WarehouseDbContext(DbContextOptions<WarehouseDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.HasIndex(p => p.Sku).IsUnique();
            entity.Property(p => p.Sku).HasMaxLength(32).IsRequired();
            entity.Property(p => p.Name).HasMaxLength(150).IsRequired();
        });

        modelBuilder.Entity<StockMovement>(entity =>
        {
            entity.HasKey(m => m.Id);
            entity.Property(m => m.Note).HasMaxLength(250);
            entity.HasOne(m => m.Product)
                  .WithMany(p => p.Movements)
                  .HasForeignKey(m => m.ProductId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}