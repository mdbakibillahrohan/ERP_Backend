using Microsoft.EntityFrameworkCore;

namespace Erp.Modules.Hrm.Infrastructure;

public class HrmDbContext(DbContextOptions<HrmDbContext> options) : DbContext(options)
{

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("hrm");

        base.OnModelCreating(modelBuilder);
    }
}
