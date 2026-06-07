using System;
using Carter;
using Erp.Module.Business;
using Erp.Modules.Hrm;
using Erp.Modules.Identity;
using Erp.Shared.Core.Persistence;
using Erp.Shared.Infrastructure.Authentication;
using Erp.Shared.Infrastructure.Middleware;
using Erp.Shared.Infrastructure.Persistence;
using Erp.Shared.Infrastructure.Validation;
using FluentValidation;
using Mapster;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Scalar.AspNetCore;
using Serilog;
using Serilog.Events;

// ── Bootstrap logger (used before DI is built) ───────────────────────────────
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    Log.Information("Starting ERP API...");

    var builder = WebApplication.CreateBuilder(args);

    // ── Serilog (replaces default .NET logging) ───────────────────────────────
    builder.Host.UseSerilog((context, services, configuration) =>
    {
        configuration
            .ReadFrom.Configuration(context.Configuration)   // supports appsettings overrides
            .ReadFrom.Services(services)
            .Enrich.FromLogContext()
            .Enrich.WithMachineName()
            .Enrich.WithThreadId()
            .Enrich.WithProcessId()
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
            .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
            .WriteTo.Console(
                outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {SourceContext}: {Message:lj}{NewLine}{Exception}")
            .WriteTo.File(
                path: "logs/erp-.log",
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 14,
                outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {SourceContext}: {Message:lj}{NewLine}{Exception}");
    });

    // ── Database Connection Factory ───────────────────────────────────────────
    var connectionString = builder.Configuration.GetConnectionString("Database")
        ?? throw new InvalidOperationException("Database connection string is missing.");
    builder.Services.AddSingleton<IDbConnectionFactory>(_ => new PostgresConnectionFactory(connectionString));

    // ── Global Exception Handler ──────────────────────────────────────────────
    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
    builder.Services.AddProblemDetails();

    // ── JWT Authentication ────────────────────────────────────────────────────
    builder.Services.AddJwtAuthentication(builder.Configuration);

    // ── MediatR + Validation Behavior ────────────────────────────────────────
    builder.Services.AddMediatR(cfg =>
    {
        cfg.RegisterServicesFromAssemblies(
            typeof(PostgresConnectionFactory).Assembly,
            typeof(HrmModule).Assembly,
            typeof(IdentityModule).Assembly,
            typeof(BusinessModule).Assembly
        );
        cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
    });

    // ── FluentValidation ─────────────────────────────────────────────────────
    builder.Services.AddValidatorsFromAssemblies([
        typeof(HrmModule).Assembly,
        typeof(IdentityModule).Assembly,
        typeof(BusinessModule).Assembly
    ]);

    // ── Mapster ───────────────────────────────────────────────────────────────
    builder.Services.AddMapster();

    // ── Carter  ── discovery across ALL module assemblies ────────────────────
    // Carter uses DependencyContextAssemblyCatalog to scan specific assemblies
    builder.Services.AddCarter(
        assemblyCatalog: new DependencyContextAssemblyCatalog(
            typeof(HrmModule).Assembly,
            typeof(IdentityModule).Assembly,
            typeof(BusinessModule).Assembly
        )
    );

    // ── OpenAPI / Scalar ──────────────────────────────────────────────────────
    builder.Services.AddOpenApi();

    // ── Module DI Registrations ───────────────────────────────────────────────
    builder.Services.AddHrmModule(builder.Configuration);
    builder.Services.AddIdentityModule(builder.Configuration);
    builder.Services.AddBusinessModule(builder.Configuration);

    // ─────────────────────────────────────────────────────────────────────────
    var app = builder.Build();

    // ── EF Core Migrations ───────────────────────────────────────────────────
    using (var scope = app.Services.CreateScope())
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        try
        {
            var hrmCtx = scope.ServiceProvider.GetRequiredService<Erp.Modules.Hrm.Infrastructure.HrmDbContext>();
            await hrmCtx.Database.MigrateAsync();
            logger.LogInformation("HRM database migrated successfully.");
            
            var identityCtx = scope.ServiceProvider.GetRequiredService<Erp.Modules.Identity.Infrastructure.Persistence.IdentityDbContext>();
            await identityCtx.Database.MigrateAsync();
            logger.LogInformation("Identity database migrated successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred during database migration.");
            throw;
        }
    }

    // ── Middleware pipeline ───────────────────────────────────────────────────
    app.UseExceptionHandler();

    // Serilog request logging — logs method, path, status code and elapsed time
    app.UseSerilogRequestLogging(options =>
    {
        options.MessageTemplate =
            "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms";
        options.GetLevel = (httpContext, elapsed, ex) =>
            ex != null || httpContext.Response.StatusCode >= 500
                ? LogEventLevel.Error
                : httpContext.Response.StatusCode >= 400
                    ? LogEventLevel.Warning
                    : LogEventLevel.Information;
        options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
        {
            diagnosticContext.Set("RequestHost", httpContext.Request.Host.Value ?? string.Empty);
            diagnosticContext.Set("RequestScheme", httpContext.Request.Scheme);
            diagnosticContext.Set("UserAgent", httpContext.Request.Headers.UserAgent.ToString());
        };
    });

    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
        app.MapScalarApiReference();
    }

    app.UseHttpsRedirection();
    app.UseAuthentication();
    app.UseAuthorization();

    app.MapGet("/", () => "ERP API is running");

    // ── Carter Routes ─────────────────────────────────────────────────────────
    app.MapCarter();

    app.Run();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "Application terminated unexpectedly.");
}
finally
{
    Log.CloseAndFlush();
}
