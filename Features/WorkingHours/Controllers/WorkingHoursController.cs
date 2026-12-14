using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QueueFlow.Common.Extensions;
using QueueFlow.Common.Responses;
using QueueFlow.Features.WorkingHours.DTOs;
using QueueFlow.Features.WorkingHours.Services;

namespace QueueFlow.Features.WorkingHours.Controllers;

/// <summary>
/// Manages weekly working hours for providers.
/// </summary>
[Authorize]
[ApiController]
[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/working-hours")]
[Tags("Working Hours")]
[Produces("application/json")]
public class WorkingHoursController(IWorkingHoursService workingHoursService) : ControllerBase
{
    /// <summary>
    /// Retrieves the weekly working hours for a specific provider (ordered Saturday to Friday).
    /// </summary>
    [HttpGet("provider/{providerId:guid}")]
    [EndpointName("GetProviderWorkingHours")]
    [EndpointSummary("Get provider working hours")]
    [EndpointDescription("Returns the weekly working hours schedule for the specified provider, ordered from Saturday to Friday.")]
    [ProducesResponseType<ApiResponse<List<WorkingHourResponse>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<WorkingHourResponse>>> GetByProvider(
        Guid providerId,
        CancellationToken cancellationToken)
    {
        var result = await workingHoursService.GetByProviderAsync(providerId, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Creates or updates weekly working hours for the authenticated provider.
    /// </summary>
    [Authorize(Roles = "Provider")]
    [HttpPut]
    [EndpointName("UpsertWorkingHours")]
    [EndpointSummary("Set or update working hours")]
    [EndpointDescription("Creates or updates working hours for one or more days of the week for the authenticated provider.")]
    [Consumes("application/json")]
    [ProducesResponseType<ApiResponse<List<WorkingHourResponse>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<ActionResult<List<WorkingHourResponse>>> Upsert(
        [FromBody] UpsertWorkingHoursRequest request,
        CancellationToken cancellationToken)
    {
        var providerId = User.GetActorId();
        if (providerId is null)
        {
            return Forbid();
        }

        var result = await workingHoursService.UpsertAsync(providerId.Value, request, cancellationToken);
        return Ok(result);
    }
}
