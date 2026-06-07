using Erp.Modules.Hrm.Domain;
using Erp.Modules.Hrm.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Modules.Hrm;

public static class DependencyInjection
{
    public static IServiceCollection AddHrmModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<HrmDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("Database"),
                npgsqlOptions => npgsqlOptions
                    .MigrationsAssembly(typeof(HrmDbContext).Assembly.FullName)
                    .MigrationsHistoryTable("__EFMigrationsHistory", "hrm")));

        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        return services;
    }
}
