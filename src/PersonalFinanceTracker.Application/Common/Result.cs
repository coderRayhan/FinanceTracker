namespace PersonalFinanceTracker.Application.Common;

public sealed record Error(string Code, string Message)
{
    public static readonly Error None = new(string.Empty, string.Empty);
    public static Error Validation(string message) => new("validation", message);
    public static Error NotFound(string message) => new("not_found", message);
    public static Error Network(string message) => new("network", message);
    public static Error Unauthenticated(string message) => new("unauthenticated", message);
    public static Error Unexpected(string message) => new("unexpected", message);
}

/// <summary>Services return results instead of throwing, so ViewModels can show one consistent message.</summary>
public class Result
{
    protected Result(bool isSuccess, Error error) { IsSuccess = isSuccess; Error = error; }
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public Error Error { get; }
    public static Result Success() => new(true, Error.None);
    public static Result Failure(Error error) => new(false, error);
    public static Result<T> Success<T>(T value) => new(value, true, Error.None);
    public static Result<T> Failure<T>(Error error) => new(default, false, error);
}

public sealed class Result<T> : Result
{
    internal Result(T? value, bool ok, Error error) : base(ok, error) { Value = value; }
    public T? Value { get; }
}
