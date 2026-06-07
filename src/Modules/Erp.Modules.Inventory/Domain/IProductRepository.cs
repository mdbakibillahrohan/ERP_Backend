using System;
using System.Threading;
using System.Threading.Tasks;

namespace Erp.Modules.Inventory.Domain;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Product product, CancellationToken cancellationToken = default);
}
