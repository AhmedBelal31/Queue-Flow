namespace QueueFlow.Common.Exceptions;

public abstract class AppException(
    string message,
    int statusCode,
    string errorCode) : Exception(message)
{
    public int StatusCode { get; } = statusCode;

    public string ErrorCode { get; } = errorCode;
}