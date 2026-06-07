using System;
using Carter;
using Erp.Modules.Hrm.Application.CreateEmployee;
using Erp.Modules.Hrm.Application.GetEmployee;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Erp.Modules.Hrm.Endpoints;

public class EmployeeEndpoints : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/hrm/employees")
                       .WithTags("Employees");

        group.MapPost("/", async (CreateEmployeeCommand command, ISender sender) =>
        {
            var result = await sender.Send(command);

            return result.IsSuccess 
                ? Results.Created($"/api/hrm/employees/{result.Value}", result.Value) 
                : Results.BadRequest(result.Error);
        });

        group.MapGet("/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetEmployeeQuery(id));

            return result.IsSuccess 
                ? Results.Ok(result.Value) 
                : Results.NotFound(result.Error);
        });
    }
}
