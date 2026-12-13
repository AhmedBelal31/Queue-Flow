using Microsoft.AspNetCore.Http;

namespace QueueFlow.Common.Exceptions;

public sealed class BadRequestException(string message)
    : AppException(
        message,
        StatusCodes.Status400BadRequest,
        "BAD_REQUEST");