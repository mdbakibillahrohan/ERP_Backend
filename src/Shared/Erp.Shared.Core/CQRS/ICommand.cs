using MediatR;

namespace Erp.Shared.Core.CQRS;

// For commands that just execute an action and return nothing
public interface ICommand : IRequest
{
}

// For commands that execute an action and return a value (e.g., a newly created ID)
public interface ICommand<out TResponse> : IRequest<TResponse>
{
}

// Handler for commands that return nothing
public interface ICommandHandler<in TCommand> : IRequestHandler<TCommand>
    where TCommand : ICommand
{
}

// Handler for commands that return a value
public interface ICommandHandler<in TCommand, TResponse> : IRequestHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
}