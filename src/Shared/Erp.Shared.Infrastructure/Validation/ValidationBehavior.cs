using Erp.Shared.Core.Results;
using FluentValidation;
using MediatR;

namespace Erp.Shared.Infrastructure.Validation;

public class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!validators.Any())
        {
            return await next(cancellationToken);
        }

        var context = new ValidationContext<TRequest>(request);

        var validationFailures = await Task.WhenAll(
            validators.Select(validator => validator.ValidateAsync(context, cancellationToken)));

        var errors = validationFailures
            .SelectMany(result => result.Errors)
            .Where(failure => failure != null)
            .Select(failure => 
            {
                // Strip out formatting slashes/backslashes from the error message
                var sanitizedMessage = failure.ErrorMessage
                    .Replace("\\", "")
                    .Replace("/", "")
                    .Trim();

                return new Error(failure.PropertyName, sanitizedMessage);
            })
            .ToList();

        if (errors.Count == 0) return await next(cancellationToken);
        
        // Combines all messages into a single clean string
        var flatMessage = string.Join(", ", errors.Select(e => e.Message));
        throw new ValidationException(flatMessage);

    }
}