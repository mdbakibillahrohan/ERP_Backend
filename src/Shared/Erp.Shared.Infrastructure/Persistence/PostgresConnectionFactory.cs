using System.Data;
using System.Threading;
using System.Threading.Tasks;
using Erp.Shared.Core.Persistence;
using Npgsql;

namespace Erp.Shared.Infrastructure.Persistence;

public class PostgresConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;

    public PostgresConnectionFactory(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<IDbConnection> CreateConnectionAsync(CancellationToken cancellationToken = default)
    {
        var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        return connection;
    }
}
