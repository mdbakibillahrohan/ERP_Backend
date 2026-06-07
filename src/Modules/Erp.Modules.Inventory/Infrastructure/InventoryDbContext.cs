using Erp.Modules.Inventory.Domain;
using Microsoft.EntityFrameworkCore;

namespace Erp.Modules.Inventory.Infrastructure;

public class InventoryDbContext : DbContext
{
    public InventoryDbContext(DbContextOptions<InventoryDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("inventory");

        modelBuilder.Entity<Product>(builder =>
        {
            builder.ToTable("products");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property(x => x.Name)
                .HasMaxLength(150)
                .IsRequired()
                .HasColumnName("name");

            builder.Property(x => x.Sku)
                .HasMaxLength(50)
                .IsRequired()
                .HasColumnName("sku");

            builder.HasIndex(x => x.Sku).IsUnique();

            builder.Property(x => x.Price)
                .HasPrecision(18, 2)
                .IsRequired()
                .HasColumnName("price");

            builder.Property(x => x.Quantity)
                .IsRequired()
                .HasColumnName("quantity");

            builder.Property(x => x.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at");

            // Ignore domain events
            builder.Ignore(x => x.DomainEvents);
        });

        base.OnModelCreating(modelBuilder);
    }
}
