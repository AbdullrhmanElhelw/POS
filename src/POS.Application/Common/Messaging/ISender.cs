namespace POS.Application.Common.Messaging;

/// <summary>The single entry point the UI uses to run a command or a query.</summary>
public interface ISender
{
    Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default);
}
