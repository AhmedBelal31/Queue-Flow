using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using QueueFlow.Common.Responses;

namespace QueueFlow.Common.Filters;

public class ApiResponseFilter : IAsyncResultFilter
{
    public async Task OnResultExecutionAsync(
        ResultExecutingContext context,
        ResultExecutionDelegate next)
    {
        if (context.Result is ObjectResult objectResult)
        {
            var statusCode = objectResult.StatusCode
                             ?? StatusCodes.Status200OK;

            var isSuccess = statusCode is >= 200 and < 300;

            var isProblemDetails =
                objectResult.Value is ProblemDetails;

            var isAlreadyWrapped =
                objectResult.Value is ApiResponse;

            if (isSuccess &&
                !isProblemDetails &&
                !isAlreadyWrapped)
            {
                objectResult.Value = ApiResponse.Ok(
                    objectResult.Value
                );
            }
        }

        await next();
    }
}