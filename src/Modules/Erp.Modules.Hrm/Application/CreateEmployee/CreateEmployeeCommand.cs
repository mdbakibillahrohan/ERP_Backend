using System;
using System.Threading;
using System.Threading.Tasks;
using Erp.Shared.Core.CQRS;
using Erp.Shared.Core.Results;
using FluentValidation;

namespace Erp.Modules.Hrm.Application.CreateEmployee;

public record CreateEmployeeCommand(
    string FirstName, 
    string LastName, 
    string Email, 
    string Department) : ICommand<Guid>;

public class CreateEmployeeCommandValidator : AbstractValidator<CreateEmployeeCommand>
{
    public CreateEmployeeCommandValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(255);
        RuleFor(x => x.Department).NotEmpty().MaximumLength(100);
    }
}

