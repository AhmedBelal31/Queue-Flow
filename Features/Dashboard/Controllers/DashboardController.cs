using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QueueFlow.Common.Extensions;
using QueueFlow.Common.Responses;
using QueueFlow.Features.Dashboard.DTOs;
using QueueFlow.Features.Dashboard.Services;

namespace QueueFlow.Features.Dashboard.Controllers;

/// <summary>
/// Provides analytics and operational statistics for the authenticated provider.
/// </summary>
[Authorize(Roles = "Provider")]
[ApiController]
[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/[controller]")]
[Tags("Dashboard")]
[Produces("application/json")]
public class DashboardController(IDashboardService dashboardService) : ControllerBase
{
    /// <summary>
    /// Returns ticket, appointment, employee performance, and top service statistics for a date range.
    /// </summary>
    [HttpGet("summary")]
    [EndpointName("GetDashboardSummary")]
    [EndpointSummary("Get provider dashboard summary")]
    [EndpointDescription("Returns aggregated queue ticket stats, appointment stats, revenue, employee performance, and top services. Defaults to the last 30 days.")]
    [ProducesResponseType<ApiResponse<DashboardSummaryResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<DashboardSummaryResponse>> GetSummary(
        [FromQuery] DateOnly? from = null,
        [FromQuery] DateOnly? to = null,
        CancellationToken cancellationToken = default)
    {
        var providerId = User.GetActorId();
        if (providerId is null)
        {
            return Forbid();
        }

        var result = await dashboardService.GetProviderSummaryAsync(providerId.Value, from, to, cancellationToken);
        return Ok(result);
    }
}
