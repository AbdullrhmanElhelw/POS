namespace POS.Application.Common.Messaging;

/// <summary>Runs the pipeline for one request type; created once per type and cached by <see cref="Sender"/>.</summary>
internal abstract class RequestExecutor<TResponse>
{
    public abstract Task<TResponse> Execute(IRequest<TResponse> request, IServiceProvider services, CancellationToken cancellationToken);
}
