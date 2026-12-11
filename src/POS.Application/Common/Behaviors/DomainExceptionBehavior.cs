using POS.Application.Common.Messaging;
using POS.Application.Common.Results;
using POS.Domain.Common;

namespace POS.Application.Common.Behaviors;

/// <summary>Turns a broken domain rule into a failed result instead of an unhandled exception.</summary>
public sealed class DomainExceptionBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : Result, IFailureFactory<TResponse>
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        try
        {
            return await next();
        }
        catch (DomainException exception)
        {
            return TResponse.FromErrors([exception.ErrorCode]);
        }
    }
}
