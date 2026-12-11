using POS.Application.Common.Results;

namespace POS.Application.Common.Messaging;

/// <summary>A request that changes state and returns a value, such as the new id.</summary>
public interface ICommand<TValue> : IRequest<Result<TValue>>;
