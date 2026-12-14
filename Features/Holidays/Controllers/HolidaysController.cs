using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QueueFlow.Common.Extensions;
using QueueFlow.Common.Responses;
using QueueFlow.Features.Holidays.DTOs;
using QueueFlow.Features.Holidays.Services;

namespace QueueFlow.Features.Holidays.Controllers;

/// <summary>
/// Manages official and exceptional holiday dates for providers.
/// </summary>
[Authorize]
[ApiController]
[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/[controller]")]
[Tags("Holidays")]
[Produces("application/json")]
public class HolidaysController(IHolidayService holidayService) : ControllerBase
{
    /// <summary>
    /// Adds a holiday date for the authenticated provider.
    /// </summary>
    [Authorize(Roles = "Provider")]
    [HttpPost]
    [EndpointName("CreateHoliday")]
    [EndpointSummary("Add a holiday date")]
    [EndpointDescription("Marks a specific date as closed (holiday/exception) for the authenticated provider.")]
    [Consumes("application/json")]
    [ProducesResponseType<ApiResponse<HolidayResponse>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<IActionResult> Create(
        [FromBody] CreateHolidayRequest request,
        CancellationToken cancellationToken)
    {
        var providerId = User.GetActorId();
        if (providerId is null)
        {
            return Forbid();
        }

        var result = await holidayService.CreateAsync(providerId.Value, request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    /// <summary>
    /// Lists all holidays for a specific provider, ordered by date.
    /// </summary>
    [HttpGet("provider/{providerId:guid}")]
    [EndpointName("GetProviderHolidays")]
    [EndpointSummary("List provider holidays")]
    [EndpointDescription("Returns all scheduled holidays for the specified provider ordered by date.")]
    [ProducesResponseType<ApiResponse<List<HolidayResponse>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<HolidayResponse>>> GetByProvider(
        Guid providerId,
        CancellationToken cancellationToken)
    {
        var result = await holidayService.GetByProviderAsync(providerId, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Deletes a holiday belonging to the authenticated provider.
    /// </summary>
    [Authorize(Roles = "Provider")]
    [HttpDelete("{id:guid}")]
    [EndpointName("DeleteHoliday")]
    [EndpointSummary("Delete a holiday")]
    [EndpointDescription("Removes a holiday date belonging to the authenticated provider.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        var providerId = User.GetActorId();
        if (providerId is null)
        {
            return Forbid();
        }

        await holidayService.DeleteAsync(providerId.Value, id, cancellationToken);
        return NoContent();
    }
}
