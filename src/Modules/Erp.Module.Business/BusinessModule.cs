using Erp.Module.Business.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Module.Business;

public static class BusinessModule
{
    public static IServiceCollection AddBusinessModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<BusinessDbContext>(options =>
        {
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(BusinessDbContext).Assembly.FullName)
                    .MigrationsHistoryTable("__EFMigrationsHistory", "business"));
        });
        return services;
    }
}