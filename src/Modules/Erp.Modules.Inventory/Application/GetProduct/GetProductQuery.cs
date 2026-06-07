using System;
using System.Threading;
using System.Threading.Tasks;
using Dapper;
using Erp.Shared.Core.CQRS;
using Erp.Shared.Core.Persistence;
using Erp.Shared.Core.Results;

namespace Erp.Modules.Inventory.Application.GetProduct;

public record GetProductQuery(Guid Id) : IQuery<ProductResponse>;

public record ProductResponse(Guid Id, string Name, string Sku, decimal Price, int Quantity, DateTime CreatedAt);

public class GetProductQueryHandler : IQueryHandler<GetProductQuery, ProductResponse>
{
    private readonly IDbConnectionFactory _dbConnectionFactory;

    public GetProductQueryHandler(IDbConnectionFactory dbConnectionFactory)
    {
        _dbConnectionFactory = dbConnectionFactory;
    }

    public async Task<Result<ProductResponse>> Handle(GetProductQuery request, CancellationToken cancellationToken)
    {
        using var connection = await _dbConnectionFactory.CreateConnectionAsync(cancellationToken);

        const string sql = @"
            SELECT 
                id AS Id, 
                name AS Name, 
                sku AS Sku, 
                price AS Price, 
                quantity AS Quantity, 
                created_at AS CreatedAt 
            FROM inventory.products 
            WHERE id = @Id";

        var product = await connection.QueryFirstOrDefaultAsync<ProductResponse>(sql, new { Id = request.Id });

        if (product is null)
        {
            return Result.Failure<ProductResponse>(
                Error.NotFound("Product.NotFound", $"Product with ID {request.Id} was not found."));
        }

        return Result.Success(product);
    }
}
