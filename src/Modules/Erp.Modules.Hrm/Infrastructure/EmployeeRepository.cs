using System;
using System.Threading;
using System.Threading.Tasks;
using Erp.Modules.Hrm.Domain;
using Microsoft.EntityFrameworkCore;

namespace Erp.Modules.Hrm.Infrastructure;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly HrmDbContext _context;

    public EmployeeRepository(HrmDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Employee employee, CancellationToken cancellationToken = default)
    {
        await _context.Employees.AddAsync(employee, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<Employee?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Employees.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }
}
