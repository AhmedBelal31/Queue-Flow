using Microsoft.AspNetCore.Http;

namespace QueueFlow.Common.Exceptions;

public sealed class ValidationException(
    Dictionary<string, string[]> errors)
    : AppException(
        "One or more validation errors occurred.",
        StatusCodes.Status400BadRequest,
        "VALIDATION_ERROR")
{
    public Dictionary<string, string[]> Errors { get; } = errors;
}