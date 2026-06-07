using System;
using Erp.Shared.Core.Domain;

namespace Erp.Modules.Hrm.Domain;

public class Employee : AggregateRoot
{
    private Employee(Guid id, string firstName, string lastName, string email, string department, DateTime createdAt)
        : base(id)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Department = department;
        CreatedAt = createdAt;
    }

    // Needed for Dapper/ORM deserialization
    private Employee() { }

    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Department { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }

    public static Employee Create(string firstName, string lastName, string email, string department)
    {
        return new Employee(
            Guid.NewGuid(),
            firstName,
            lastName,
            email,
            department,
            DateTime.UtcNow
        );
    }
}
