using Carter;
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

        group.MapGet("", () =>
        {
            return "Hello World!";
        });
    }
}
