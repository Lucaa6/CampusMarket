namespace CampusMarket.Features.Shared;

public enum ErrorType
{
    Validation,
    NotFound,
    Conflict,
    Forbidden
}

public sealed record Error(ErrorType Type, string Message)
{
    public static Error Validation(string message) => new(ErrorType.Validation, message);
    public static Error NotFound(string message = "Resource not found.") => new(ErrorType.NotFound, message);
    public static Error Conflict(string message) => new(ErrorType.Conflict, message);
    public static Error Forbidden(string message = "You are not allowed to perform this action.") => new(ErrorType.Forbidden, message);
}

public sealed class Result<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public Error? Error { get; }

    private Result(T value)
    {
        IsSuccess = true;
        Value = value;
        Error = null;
    }

    private Result(Error error)
    {
        IsSuccess = false;
        Value = default;
        Error = error;
    }

    public static Result<T> Success(T value) => new(value);
    public static Result<T> Failure(Error error) => new(error);
    public static Result<T> Validation(string message) => new(Error.Validation(message));
    public static Result<T> NotFound(string message = "Resource not found.") => new(Error.NotFound(message));
    public static Result<T> Conflict(string message) => new(Error.Conflict(message));
    public static Result<T> Forbidden(string message = "You are not allowed to perform this action.") => new(Error.Forbidden(message));

    public static implicit operator Result<T>(T value) => Success(value);
    public static implicit operator Result<T>(Error error) => Failure(error);
}

public sealed class Result
{
    public bool IsSuccess { get; }
    public Error? Error { get; }

    private Result(bool isSuccess, Error? error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }

    public static Result Success() => new(true, null);
    public static Result Failure(Error error) => new(false, error);
    public static Result Validation(string message) => new(false, Error.Validation(message));
    public static Result NotFound(string message = "Resource not found.") => new(false, Error.NotFound(message));
    public static Result Conflict(string message) => new(false, Error.Conflict(message));

    public static implicit operator Result(Error error) => Failure(error);
}
