namespace POS.Application.Common.Results;

/// <summary>Lets pipeline behaviors build a failed result of the exact response type.</summary>
public interface IFailureFactory<out TSelf>
{
    static abstract TSelf FromErrors(IReadOnlyList<string> errors);
}
