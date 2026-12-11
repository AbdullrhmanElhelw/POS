namespace POS.Application.Common.Results;

/// <summary>
/// Outcome of an application operation. Errors are culture-neutral codes
/// that the presentation layer translates.
/// </summary>
public class Result : IFailureFactory<Result>
{
    protected Result(IReadOnlyList<string> errors) => Errors = errors;

    public IReadOnlyList<string> Errors { get; }

    public bool IsSuccess => Errors.Count == 0;

    public static Result Success() => new([]);

    public static Result Failure(params string[] errors) => new(errors);

    public static Result FromErrors(IReadOnlyList<string> errors) => new(errors);
}
