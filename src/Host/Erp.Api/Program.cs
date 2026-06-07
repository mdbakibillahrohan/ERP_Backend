using Carter;
using Erp.Module.Business;
using Erp.Modules.Hrm;
using Erp.Modules.Identity;
using Erp.Modules.Inventory;
using Erp.Shared.Core.Persistence;
using Erp.Shared.Infrastructure.Authentication;
using Erp.Shared.Infrastructure.Middleware;
using Erp.Shared.Infrastructure.Persistence;
using Erp.Shared.Infrastructure.Validation;
using FluentValidation;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add Database Connection Factory
var connectionString = builder.Configuration.GetConnectionString("Database")
    ?? throw new InvalidOperationException("Database connection string is missing.");
builder.Services.AddSingleton<IDbConnectionFactory>(_ => new PostgresConnectionFactory(connectionString));

// Add Global Exception Handler
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// Add JWT Authentication
builder.Services.AddJwtAuthentication(builder.Configuration);

// Add MediatR with pipeline behaviors
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblies(
        typeof(PostgresConnectionFactory).Assembly,
        typeof(HrmModule).Assembly,
        typeof(InventoryModule).Assembly,
        typeof(IdentityModule).Assembly,
        typeof(BusinessModule).Assembly
    );
    cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
});

// Register FluentValidation Validators
builder.Services.AddValidatorsFromAssemblies([
    typeof(HrmModule).Assembly,
    typeof(InventoryModule).Assembly,
    typeof(IdentityModule).Assembly,
    typeof(BusinessModule).Assembly
]);

// Register Mapster
builder.Services.AddMapster();

// Register Carter Modules
builder.Services.AddCarter();

// Register Documentation
builder.Services.AddOpenApi();


// Add Module Dependencies
builder.Services.AddHrmModule(builder.Configuration);
builder.Services.AddInventoryModule(builder.Configuration);
builder.Services.AddIdentityModule(builder.Configuration);
builder.Services.AddBusinessModule(builder.Configuration);


// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Initialize Database
try
{
    using var scope = app.Services.CreateScope();
    var hrmContext = scope.ServiceProvider.GetRequiredService<Erp.Modules.Hrm.Infrastructure.HrmDbContext>();
    await hrmContext.Database.MigrateAsync();

    var inventoryContext = scope.ServiceProvider.GetRequiredService<Erp.Modules.Inventory.Infrastructure.InventoryDbContext>();
    await inventoryContext.Database.MigrateAsync();
}
catch (Exception ex)
{
    var logger = app.Services.GetRequiredService<ILogger<Program>>();
    logger.LogError(ex, "An error occurred during database migration.");
}

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.MapGet($"/", () => "Application is running");
// Map Carter Routes
app.MapCarter();

app.Run();
