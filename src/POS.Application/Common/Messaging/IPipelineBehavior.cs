namespace POS.Application.Common.Messaging;

/// <summary>Cross-cutting step wrapped around every handler (authorization, validation, ...).</summary>
public interface IPipelineBehavior<in TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken);
}
