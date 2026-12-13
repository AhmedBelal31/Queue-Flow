using Microsoft.AspNetCore.Http;

namespace QueueFlow.Common.Exceptions;

public sealed class ConflictException(string message)
    : AppException(
        message,
        StatusCodes.Status409Conflict,
        "RESOURCE_CONFLICT");