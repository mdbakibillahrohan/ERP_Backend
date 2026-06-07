using Erp.Modules.Hrm.Domain;
using Microsoft.EntityFrameworkCore;

namespace Erp.Modules.Hrm.Infrastructure;

public class HrmDbContext(DbContextOptions<HrmDbContext> options) : DbContext(options)
{
    public DbSet<Employee> Employees => Set<Employee>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("hrm");

        modelBuilder.Entity<Employee>(builder =>
        {
            builder.ToTable("employees");
            
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");

            builder.Property(x => x.FirstName)
                .HasMaxLength(100)
                .IsRequired()
                .HasColumnName("first_name");

            builder.Property(x => x.LastName)
                .HasMaxLength(100)
                .IsRequired()
                .HasColumnName("last_name");

            builder.Property(x => x.Email)
                .HasMaxLength(255)
                .IsRequired()
                .HasColumnName("email");

            builder.HasIndex(x => x.Email).IsUnique();

            builder.Property(x => x.Department)
                .HasMaxLength(100)
                .IsRequired()
                .HasColumnName("department");

            builder.Property(x => x.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at");

            // Ignore domain events from EF mapping
            builder.Ignore(x => x.DomainEvents);
        });

        base.OnModelCreating(modelBuilder);
    }
}
