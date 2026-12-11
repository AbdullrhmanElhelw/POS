namespace POS.Application.Common.Messaging;

public delegate Task<TResponse> RequestHandlerDelegate<TResponse>();
