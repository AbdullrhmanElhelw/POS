namespace POS.Application.Common.Messaging;

/// <summary>Marker for a message that is handled by exactly one handler and produces a response.</summary>
public interface IRequest<out TResponse>;
