using POS.Application.Common.Results;

namespace POS.Application.Common.Messaging;

/// <summary>A request that only reads state.</summary>
public interface IQuery<TValue> : IRequest<Result<TValue>>;
