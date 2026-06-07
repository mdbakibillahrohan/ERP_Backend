using Erp.Modules.Inventory.Domain;
using Erp.Modules.Inventory.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Modules.Inventory;

public static class DependencyInjection
{
    public static IServiceCollection AddInventoryModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<InventoryDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("Database"),
                npgsqlOptions => npgsqlOptions
                    .MigrationsAssembly(typeof(InventoryDbContext).Assembly.FullName)
                    .MigrationsHistoryTable("__EFMigrationsHistory", "inventory")));

        services.AddScoped<IProductRepository, ProductRepository>();
        return services;
    }
}
