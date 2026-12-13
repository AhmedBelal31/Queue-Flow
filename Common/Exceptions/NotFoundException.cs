using Microsoft.AspNetCore.Http;

namespace QueueFlow.Common.Exceptions;

public sealed class NotFoundException(string message)
    : AppException(
        message,
        StatusCodes.Status404NotFound,
        "RESOURCE_NOT_FOUND");