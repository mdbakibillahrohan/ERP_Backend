using Microsoft.EntityFrameworkCore;

namespace Erp.Module.Business.Infrastructure.Persistence;

public class BusinessDbContext(DbContextOptions<BusinessDbContext> options):DbContext(options)
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        
    }
}