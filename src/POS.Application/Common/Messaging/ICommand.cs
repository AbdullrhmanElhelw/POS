using POS.Application.Common.Results;

namespace POS.Application.Common.Messaging;

/// <summary>A request that changes state and returns only success or errors.</summary>
public interface ICommand : IRequest<Result>;
