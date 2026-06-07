using System;
using Carter;
using Erp.Modules.Inventory.Application.CreateProduct;
using Erp.Modules.Inventory.Application.GetProduct;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Erp.Modules.Inventory.Endpoints;

public class ProductEndpoints : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/inventory/products")
                       .WithTags("Products");

        group.MapPost("/", async (CreateProductCommand command, ISender sender) =>
        {
            var result = await sender.Send(command);

            return result.IsSuccess 
                ? Results.Created($"/api/inventory/products/{result.Value}", result.Value) 
                : Results.BadRequest(result.Error);
        });

        group.MapGet("/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetProductQuery(id));

            return result.IsSuccess 
                ? Results.Ok(result.Value) 
                : Results.NotFound(result.Error);
        });
    }
}
