using MediatR;

namespace Erp.Shared.Core.CQRS;

// Queries always look for data, so they must always have a return type
public interface IQuery<out TResponse> : IRequest<TResponse>
{
}

// Handler for processing queries
public interface IQueryHandler<in TQuery, TResponse> : IRequestHandler<TQuery, TResponse>
    where TQuery : IQuery<TResponse>
{
}