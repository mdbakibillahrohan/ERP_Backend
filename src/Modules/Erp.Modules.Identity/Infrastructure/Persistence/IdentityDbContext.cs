using Erp.Modules.Identity.Domain;
using Microsoft.EntityFrameworkCore;

namespace Erp.Modules.Identity.Infrastructure.Persistence;

public class IdentityDbContext(DbContextOptions<IdentityDbContext> options):DbContext(options)
{
    public DbSet<UserType> UserTypes { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<UserBusiness>  UserBusinesses { get; set; }
    public DbSet<UserToken> UserTokens { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        
    }
}