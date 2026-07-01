using FridgeApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FridgeApp.Data;

public class FridgeDbContext : DbContext
{
    public FridgeDbContext(DbContextOptions<FridgeDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();

    public DbSet<ProductType> ProductTypes => Set<ProductType>();

    public DbSet<ProductMovement> ProductMovements => Set<ProductMovement>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProductType>(entity =>
        {
            entity.ToTable("ProductTypes");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).IsRequired().HasMaxLength(100);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Products");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).IsRequired().HasMaxLength(150);
            entity.Property(x => x.Description).HasMaxLength(500);
            entity.Property(x => x.StockAmount).HasDefaultValue(0);
            entity.HasOne(x => x.ProductType)
                .WithMany(x => x.Products)
                .HasForeignKey(x => x.ProductTypeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ProductMovement>(entity =>
        {
            entity.ToTable("ProductMovements");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.MovementDate).IsRequired();
            entity.Property(x => x.Amount).IsRequired();
            entity.Property(x => x.Direction).IsRequired();
            entity.HasOne(x => x.Product)
                .WithMany(x => x.Movements)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
