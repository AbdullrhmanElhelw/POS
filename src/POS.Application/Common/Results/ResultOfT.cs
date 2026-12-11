namespace POS.Application.Common.Results;

public sealed class Result<T> : Result, IFailureFactory<Result<T>>
{
    private Result(T? value, IReadOnlyList<string> errors) : base(errors) => Value = value;

    public T? Value { get; }

    public static Result<T> Success(T value) => new(value, []);

    public new static Result<T> Failure(params string[] errors) => new(default, errors);

    public new static Result<T> FromErrors(IReadOnlyList<string> errors) => new(default, errors);
}
