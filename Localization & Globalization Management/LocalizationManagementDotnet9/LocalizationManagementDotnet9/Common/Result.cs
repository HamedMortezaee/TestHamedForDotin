namespace LocalizationManagementDotnet9.Common;

public sealed class Result<T> where T : class
{
    public bool IsSuccess { get; }

    public T? Value { get; }

    public string? ErrorCode { get; }

    private Result(
        bool isSuccess,
        T? value,
        string? errorCode)
    {
        IsSuccess = isSuccess;
        Value = value;
        ErrorCode = errorCode;
    }

    public static Result<T> Success(T value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return new Result<T>(
            true,
            value,
            null);
    }

    public static Result<T> Failure(string errorCode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(errorCode);

        return new Result<T>(
            false,
            null,
            errorCode);
    }
}