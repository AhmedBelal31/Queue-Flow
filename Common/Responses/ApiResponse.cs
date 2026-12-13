namespace QueueFlow.Common.Responses;

public class ApiResponse<T>
{
    public bool Success { get; init; }

    public string? Message { get; init; }

    public T? Data { get; init; }
}

public class ApiResponse : ApiResponse<object?>
{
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
