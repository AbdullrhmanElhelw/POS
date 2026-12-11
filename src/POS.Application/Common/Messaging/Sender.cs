using System.Collections.Concurrent;

namespace POS.Application.Common.Messaging;

/// <summary>A small in-process mediator: finds the handler for a request and runs it through the pipeline behaviors.</summary>
public sealed class Sender(IServiceProvider services) : ISender
{
    private static readonly ConcurrentDictionary<Type, object> Executors = new();

    public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var executor = (RequestExecutor<TResponse>)Executors.GetOrAdd(
            request.GetType(),
            requestType => Activator.CreateInstance(typeof(RequestExecutor<,>).MakeGenericType(requestType, typeof(TResponse)))!);

        return executor.Execute(request, services, cancellationToken);
    }
}
