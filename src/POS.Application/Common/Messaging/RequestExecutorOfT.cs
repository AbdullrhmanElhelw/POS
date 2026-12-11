using Microsoft.Extensions.DependencyInjection;

namespace POS.Application.Common.Messaging;

internal sealed class RequestExecutor<TRequest, TResponse> : RequestExecutor<TResponse>
    where TRequest : IRequest<TResponse>
{
    public override Task<TResponse> Execute(IRequest<TResponse> request, IServiceProvider services, CancellationToken cancellationToken)
    {
        var typed = (TRequest)request;
        var handler = services.GetRequiredService<IRequestHandler<TRequest, TResponse>>();
        var behaviors = services.GetServices<IPipelineBehavior<TRequest, TResponse>>().Reverse().ToList();

        RequestHandlerDelegate<TResponse> pipeline = () => handler.Handle(typed, cancellationToken);
        foreach (var behavior in behaviors)
        {
            var next = pipeline;
            pipeline = () => behavior.Handle(typed, next, cancellationToken);
        }

        return pipeline();
    }
}
