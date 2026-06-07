using Microsoft.EntityFrameworkCore;

namespace Erp.Modules.Inventory.Infrastructure;

public class InventoryDbContext(DbContextOptions<InventoryDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("inventory");

        

        base.OnModelCreating(modelBuilder);
    }
}
