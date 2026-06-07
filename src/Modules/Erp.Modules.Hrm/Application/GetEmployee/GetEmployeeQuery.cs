using System;
using System.Threading;
using System.Threading.Tasks;
using Dapper;
using Erp.Shared.Core.CQRS;
using Erp.Shared.Core.Persistence;
using Erp.Shared.Core.Results;

namespace Erp.Modules.Hrm.Application.GetEmployee;

public record GetEmployeeQuery(Guid Id) : IQuery<EmployeeResponse>;

public record EmployeeResponse(Guid Id, string FirstName, string LastName, string Email, string Department, DateTime CreatedAt);

public class GetEmployeeQueryHandler : IQueryHandler<GetEmployeeQuery, EmployeeResponse>
{
    private readonly IDbConnectionFactory _dbConnectionFactory;

    public GetEmployeeQueryHandler(IDbConnectionFactory dbConnectionFactory)
    {
        _dbConnectionFactory = dbConnectionFactory;
    }

    public async Task<Result<EmployeeResponse>> Handle(GetEmployeeQuery request, CancellationToken cancellationToken)
    {
        using var connection = await _dbConnectionFactory.CreateConnectionAsync(cancellationToken);

        const string sql = @"
            SELECT 
                id AS Id, 
                first_name AS FirstName, 
                last_name AS LastName, 
                email AS Email, 
                department AS Department, 
                created_at AS CreatedAt 
            FROM hrm.employees 
            WHERE id = @Id";

        var employee = await connection.QueryFirstOrDefaultAsync<EmployeeResponse>(sql, new { Id = request.Id });

        if (employee is null)
        {
            return Result.Failure<EmployeeResponse>(
                Error.NotFound("Employee.NotFound", $"Employee with ID {request.Id} was not found."));
        }

        return Result.Success(employee);
    }
}
