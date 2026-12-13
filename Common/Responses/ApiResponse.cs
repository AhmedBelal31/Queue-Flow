namespace QueueFlow.Common.Responses;


public class ApiResponse
{
    public bool Success { get; init; }

    public string? Message { get; init; }

    public object? Data { get; init; }

    public static ApiResponse Ok(
        object? data,
        string? message = null)
    {
        return new ApiResponse
        {
            Success = true,
            Message = message,
            Data = data
        };
    }
}