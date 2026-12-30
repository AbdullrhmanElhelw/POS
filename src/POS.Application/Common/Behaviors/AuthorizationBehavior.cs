using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;

namespace POS.Application.Common.Behaviors;

/// <summary>Rejects a request when it needs a permission the current user does not hold.</summary>
public sealed class AuthorizationBehavior<TRequest, TResponse>(ICurrentUser currentUser) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : Result, IFailureFactory<TResponse>
{
    public Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken) =>
        request is IRequirePermission required && !IsAuthorized(required)
            ? Task.FromResult(TResponse.FromErrors([CommonErrors.Forbidden]))
            : next();

    private bool IsAuthorized(IRequirePermission required) =>
        currentUser.HasPermission(required.Permission)
        || (required.AlternativePermissions?.Any(currentUser.HasPermission) ?? false);
}
