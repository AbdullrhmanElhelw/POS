namespace POS.Domain.Common;

/// <summary>
/// Raised when a business rule is broken. The message is a culture-neutral error code
/// that the presentation layer translates.
/// </summary>
public sealed class DomainException(string errorCode) : Exception(errorCode)
{
    public string ErrorCode { get; } = errorCode;
}
