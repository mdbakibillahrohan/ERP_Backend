using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace Erp.Shared.Core.Persistence;

public interface IDbConnectionFactory
{
    Task<IDbConnection> CreateConnectionAsync(CancellationToken cancellationToken = default);
}
