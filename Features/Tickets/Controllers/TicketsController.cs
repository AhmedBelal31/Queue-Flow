using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QueueFlow.Common.Extensions;
using QueueFlow.Common.Responses;
using QueueFlow.Data;
using QueueFlow.Features.Tickets.DTOs;
using QueueFlow.Features.Tickets.Services;

namespace QueueFlow.Features.Tickets.Controllers;

/// <summary>
/// Manages queue tickets: joining queues, tracking position, calling next, completing, and cancelling.
/// </summary>
[Authorize]
[ApiController]
[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/[controller]")]
[Tags("Tickets")]
[Produces("application/json")]
public class TicketsController(
    ICustomerTicketService customerTicketService,
    IStaffTicketService staffTicketService,
    QueueFlowDbContext context) : ControllerBase
{
    /// <summary>
    /// Joins an open queue and issues the next sequential ticket number.
    /// </summary>
    [Authorize(Roles = "Customer")]
    [HttpPost("join/{queueId:guid}")]
    [EndpointName("JoinQueue")]
    [EndpointSummary("Join a queue")]
    [EndpointDescription("Issues a new ticket in an open queue for the authenticated customer using optimistic concurrency.")]
    [ProducesResponseType<ApiResponse<TicketResponse>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<IActionResult> JoinQueue(
        Guid queueId,
        CancellationToken cancellationToken)
    {
        var customerId = User.GetActorId();
        if (customerId is null)
        {
            return Forbid();
        }

        var result = await customerTicketService.JoinQueueAsync(customerId.Value, queueId, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    /// <summary>
    /// Lists all tickets for the authenticated customer with current position and estimated wait time.
    /// </summary>
    [Authorize(Roles = "Customer")]
    [HttpGet("my")]
    [EndpointName("GetMyTickets")]
    [EndpointSummary("Get my tickets")]
    [EndpointDescription("Returns the authenticated customer's tickets including people ahead and estimated wait time.")]
    [ProducesResponseType<ApiResponse<List<TicketResponse>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<TicketResponse>>> GetMyTickets(CancellationToken cancellationToken)
    {
        var customerId = User.GetActorId();
        if (customerId is null)
        {
            return Forbid();
        }

        var result = await customerTicketService.GetMyTicketsAsync(customerId.Value, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Cancels a waiting ticket belonging to the authenticated customer.
    /// </summary>
    [Authorize(Roles = "Customer")]
    [HttpPatch("{id:guid}/cancel")]
    [EndpointName("CancelTicket")]
    [EndpointSummary("Cancel a ticket")]
    [EndpointDescription("Cancels a waiting ticket owned by the authenticated customer.")]
    [ProducesResponseType<ApiResponse<TicketResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<TicketResponse>> Cancel(
        Guid id,
        CancellationToken cancellationToken)
    {
        var customerId = User.GetActorId();
        if (customerId is null)
        {
            return Forbid();
        }

        var result = await customerTicketService.CancelAsync(customerId.Value, id, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Calls the next waiting ticket in a queue and transitions it to InProgress.
    /// </summary>
    [Authorize(Roles = "Provider,Employee")]
    [HttpPost("call-next/{queueId:guid}")]
    [EndpointName("CallNextTicket")]
    [EndpointSummary("Call next ticket")]
    [EndpointDescription("Calls the earliest waiting ticket in the queue and marks it InProgress using optimistic concurrency.")]
    [ProducesResponseType<ApiResponse<TicketResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<ActionResult<TicketResponse>> CallNext(
        Guid queueId,
        CancellationToken cancellationToken)
    {
        var (providerId, employeeId) = await ResolveStaffContextAsync(cancellationToken);
        if (providerId is null)
        {
            return Forbid();
        }

        var result = await staffTicketService.CallNextAsync(providerId.Value, employeeId, queueId, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Marks a called ticket as InProgress once the customer arrives at the counter.
    /// </summary>
    [Authorize(Roles = "Provider,Employee")]
    [HttpPatch("{id:guid}/start")]
    [EndpointName("StartTicket")]
    [EndpointSummary("Start serving a called ticket")]
    [EndpointDescription("Transitions a Called ticket to InProgress once the customer arrives.")]
    [ProducesResponseType<ApiResponse<TicketResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<TicketResponse>> Start(
        Guid id,
        CancellationToken cancellationToken)
    {
        var (providerId, _) = await ResolveStaffContextAsync(cancellationToken);
        if (providerId is null)
        {
            return Forbid();
        }

        var result = await staffTicketService.StartAsync(providerId.Value, id, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Marks an in-progress ticket as Completed.
    /// </summary>
    [Authorize(Roles = "Provider,Employee")]
    [HttpPatch("{id:guid}/complete")]
    [EndpointName("CompleteTicket")]
    [EndpointSummary("Complete a ticket")]
    [EndpointDescription("Marks an in-progress ticket as Completed.")]
    [ProducesResponseType<ApiResponse<TicketResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<TicketResponse>> Complete(
        Guid id,
        CancellationToken cancellationToken)
    {
        var (providerId, _) = await ResolveStaffContextAsync(cancellationToken);
        if (providerId is null)
        {
            return Forbid();
        }

        var result = await staffTicketService.CompleteAsync(providerId.Value, id, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Marks an in-progress ticket as NoShow.
    /// </summary>
    [Authorize(Roles = "Provider,Employee")]
    [HttpPatch("{id:guid}/no-show")]
    [EndpointName("MarkTicketNoShow")]
    [EndpointSummary("Mark ticket as NoShow")]
    [EndpointDescription("Marks an in-progress ticket as NoShow when the customer does not appear.")]
    [ProducesResponseType<ApiResponse<TicketResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<TicketResponse>> MarkNoShow(
        Guid id,
        CancellationToken cancellationToken)
    {
        var (providerId, _) = await ResolveStaffContextAsync(cancellationToken);
        if (providerId is null)
        {
            return Forbid();
        }

        var result = await staffTicketService.MarkNoShowAsync(providerId.Value, id, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Reassigns an in-progress ticket to another available employee in the same provider.
    /// </summary>
    [Authorize(Roles = "Provider,Employee")]
    [HttpPatch("{id:guid}/reassign")]
    [EndpointName("ReassignTicket")]
    [EndpointSummary("Reassign ticket to another employee")]
    [EndpointDescription("Transfers an in-progress ticket to another active, currently available employee belonging to the same provider.")]
    [Consumes("application/json")]
    [ProducesResponseType<ApiResponse<TicketResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<ActionResult<TicketResponse>> Reassign(
        Guid id,
        [FromBody] ReassignTicketRequest request,
        CancellationToken cancellationToken)
    {
        var (providerId, _) = await ResolveStaffContextAsync(cancellationToken);
        if (providerId is null)
        {
            return Forbid();
        }

        var result = await staffTicketService.ReassignAsync(providerId.Value, id, request.EmployeeId, cancellationToken);
        return Ok(result);
    }

    private async Task<(Guid? ProviderId, Guid? EmployeeId)> ResolveStaffContextAsync(CancellationToken cancellationToken)
    {
        var actorId = User.GetActorId();
        if (actorId is null)
        {
            return (null, null);
        }

        if (User.GetRole() == "Provider")
        {
            return (actorId.Value, null);
        }

        var providerId = await context.Employees
            .AsNoTracking()
            .Where(e => e.Id == actorId.Value && e.IsActive)
            .Select(e => (Guid?)e.ProviderId)
            .FirstOrDefaultAsync(cancellationToken);

        return (providerId, actorId.Value);
    }
}
