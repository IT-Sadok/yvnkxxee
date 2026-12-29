using PropertyAdmin.Application.Mediator.Interfaces;

namespace PropertyAdmin.Application.Mediator;

public sealed class Mediator : IMediator
{
    private readonly IServiceProvider _serviceProvider;

    public Mediator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task SendAsync<TCommand> (TCommand command, CancellationToken cancellationToken = default)
        where TCommand : ICommand
    {
        var handler = _serviceProvider.GetService(typeof(ICommandHandler<TCommand>)) as ICommandHandler<TCommand>;

        if (handler is null)
            throw new InvalidOperationException($"Handler not registered for {typeof(TCommand).Name}");

        await handler.HandleAsync(command, cancellationToken);
    }

    public async Task<TResponse> QueryAsync<TQuery, TResponse>(TQuery query, CancellationToken cancellationToken = default)
        where TQuery : IQuery<TResponse>
    {
        var handler = _serviceProvider.GetService(typeof(IQueryHandler<TQuery, TResponse>))
            as IQueryHandler<TQuery, TResponse>;
        
        if (handler is null)
            throw new InvalidOperationException($"Handler not registered for {typeof(TQuery).Name}");
        
        return await handler.HandleAsync(query, cancellationToken);
    }
}