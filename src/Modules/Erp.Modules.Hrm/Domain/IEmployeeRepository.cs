using System;
using System.Threading;
using System.Threading.Tasks;

namespace Erp.Modules.Hrm.Domain;

public interface IEmployeeRepository
{
    Task<Employee?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Employee employee, CancellationToken cancellationToken = default);
}
