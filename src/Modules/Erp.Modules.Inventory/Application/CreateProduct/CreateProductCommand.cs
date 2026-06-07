using System;
using System.Threading;
using System.Threading.Tasks;
using Erp.Shared.Core.CQRS;
using Erp.Shared.Core.Results;
using FluentValidation;

namespace Erp.Modules.Inventory.Application.CreateProduct;

public record CreateProductCommand(
    string Name, 
    string Sku, 
    decimal Price, 
    int Quantity) : ICommand<Guid>;

public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Sku).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Price).GreaterThan(0);
        RuleFor(x => x.Quantity).GreaterThanOrEqualTo(0);
    }
}

