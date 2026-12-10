namespace TaskManager.Application.Common;

public class Result<T>
{
    public bool IsSuccess { get; }
    public T? Data { get; }
    public string? ErrorCode { get; }
    public string? ErrorMessage { get; }
    public int StatusCode { get; }

    private Result(bool isSuccess, T? data, string? errorCode, string? errorMessage, int statusCode)
    {
        IsSuccess = isSuccess;
        Data = data;
        ErrorCode = errorCode;
        ErrorMessage = errorMessage;
        StatusCode = statusCode;
    }

    public static Result<T> Success(T data, int statusCode = 200)
        => new(true, data, null, null, statusCode);

    public static Result<T> Failure(string errorCode, string errorMessage, int statusCode = 400)
        => new(false, default, errorCode, errorMessage, statusCode);
}