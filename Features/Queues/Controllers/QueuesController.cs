using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QueueFlow.Common.Extensions;
using QueueFlow.Common.Responses;
using QueueFlow.Data;
using QueueFlow.Features.Queues.DTOs;
using QueueFlow.Features.Queues.Services;

namespace QueueFlow.Features.Queues.Controllers;

/// <summary>
/// Manages daily service queues for providers.
/// </summary>
[Authorize]
[ApiController]
[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/[controller]")]
[Tags("Queues")]
[Produces("application/json")]
public class QueuesController(
    IQueueService queueService,
    QueueFlowDbContext context) : ControllerBase
{
    /// <summary>
    /// Creates a new daily queue for a provider service.
    /// </summary>
    [Authorize(Roles = "Provider,Employee")]
    [HttpPost]
    [EndpointName("CreateQueue")]
    [EndpointSummary("Create a new queue")]
    [EndpointDescription("Creates a daily queue for a service after checking provider holidays and working hours.")]
    [Consumes("application/json")]
    [ProducesResponseType<ApiResponse<QueueResponse>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<IActionResult> Create(
        [FromBody] CreateQueueRequest request,
        CancellationToken cancellationToken)
    {
        var providerId = await ResolveProviderIdAsync(cancellationToken);
        if (providerId is null)
        {
            return Forbid();
        }

        var result = await queueService.CreateAsync(providerId.Value, request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>
    /// Lists queues for a specific provider, optionally filtered by date.
    /// </summary>
    [HttpGet("provider/{providerId:guid}")]
    [EndpointName("GetProviderQueues")]
    [EndpointSummary("List provider queues")]
    [EndpointDescription("Returns queues for a provider, optionally filtered by a specific date (yyyy-MM-dd).")]
    [ProducesResponseType<ApiResponse<List<QueueResponse>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<QueueResponse>>> GetByProvider(
        Guid providerId,
        [FromQuery] DateOnly? date = null,
        CancellationToken cancellationToken = default)
    {
        var result = await queueService.GetByProviderAsync(providerId, date, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Retrieves a single queue by its unique identifier.
    /// </summary>
    [HttpGet("{id:guid}")]
    [EndpointName("GetQueueById")]
    [EndpointSummary("Get queue by ID")]
    [EndpointDescription("Returns details of a single queue by GUID.")]
    [ProducesResponseType<ApiResponse<QueueResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<QueueResponse>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await queueService.GetByIdAsync(id, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Updates the status of a queue (Open, Paused, Closed). Allowed for Provider and Employee.
    /// </summary>
    [Authorize(Roles = "Provider,Employee")]
    [HttpPatch("{id:guid}/status")]
    [EndpointName("UpdateQueueStatus")]
    [EndpointSummary("Update queue status")]
    [EndpointDescription("Opens, pauses, or closes a queue. Accessible by the owning provider or their employees.")]
    [Consumes("application/json")]
    [ProducesResponseType<ApiResponse<QueueResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<QueueResponse>> UpdateStatus(
        Guid id,
        [FromBody] UpdateQueueStatusRequest request,
        CancellationToken cancellationToken)
    {
        var providerId = await ResolveProviderIdAsync(cancellationToken);
        if (providerId is null)
        {
            return Forbid();
        }

        var result = await queueService.UpdateStatusAsync(providerId.Value, id, request.Status, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Deletes a queue belonging to the authenticated provider.
    /// </summary>
    [Authorize(Roles = "Provider")]
    [HttpDelete("{id:guid}")]
    [EndpointName("DeleteQueue")]
    [EndpointSummary("Delete a queue")]
    [EndpointDescription("Deletes a queue belonging to the authenticated provider.")]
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

        await queueService.DeleteAsync(providerId.Value, id, cancellationToken);
        return NoContent();
    }

    private async Task<Guid?> ResolveProviderIdAsync(CancellationToken cancellationToken)
    {
        var actorId = User.GetActorId();
        if (actorId is null)
        {
            return null;
        }

        if (User.GetRole() == "Provider")
        {
            return actorId.Value;
        }

        return await context.Employees
            .AsNoTracking()
            .Where(e => e.Id == actorId.Value && e.IsActive)
            .Select(e => (Guid?)e.ProviderId)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
