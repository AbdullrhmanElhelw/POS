using FluentValidation;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;

namespace POS.Application.Common.Behaviors;

/// <summary>Runs every FluentValidation validator of the request before its handler.</summary>
public sealed class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : Result, IFailureFactory<TResponse>
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var context = new ValidationContext<TRequest>(request);
        var errors = new List<string>();

        foreach (var validator in validators)
        {
            var result = await validator.ValidateAsync(context, cancellationToken);
            errors.AddRange(result.Errors.Select(e => e.ErrorMessage));
        }

        return errors.Count > 0
            ? TResponse.FromErrors(errors.Distinct().ToList())
            : await next();
    }
}
