namespace POS.Application.Common.Abstractions;

/// <summary>Raised by the unit of work when a concurrent update won the race for the same data.</summary>
public sealed class ConcurrencyConflictException(Exception inner)
    : Exception("The data was changed by another operation.", inner);
