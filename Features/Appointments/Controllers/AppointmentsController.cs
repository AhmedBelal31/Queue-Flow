using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QueueFlow.Common.Extensions;
using QueueFlow.Common.Responses;
using QueueFlow.Data;
using QueueFlow.Features.Appointments.DTOs;
using QueueFlow.Features.Appointments.Enums;
using QueueFlow.Features.Appointments.Services;

namespace QueueFlow.Features.Appointments.Controllers;

/// <summary>
/// Manages appointment slot discovery, 3-minute holds, confirmations, cancellations, and provider scheduling.
/// </summary>
[Authorize]
[ApiController]
[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/[controller]")]
[Tags("Appointments")]
[Produces("application/json")]
public class AppointmentsController(
    IAppointmentService appointmentService,
    QueueFlowDbContext context) : ControllerBase
{
    /// <summary>
    /// Lists available time slots for a service and employee on a given date.
    /// </summary>
    [HttpGet("available-slots")]
    [EndpointName("GetAvailableSlots")]
    [EndpointSummary("Get available time slots")]
    [EndpointDescription("Calculates available appointment slots based on provider holidays, working hours, service duration, and existing active bookings.")]
    [ProducesResponseType<ApiResponse<List<AvailableSlotResponse>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<List<AvailableSlotResponse>>> GetAvailableSlots(
        [FromQuery] Guid serviceId,
        [FromQuery] Guid employeeId,
        [FromQuery] DateOnly date,
        CancellationToken cancellationToken)
    {
        var result = await appointmentService.GetAvailableSlotsAsync(serviceId, employeeId, date, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Holds an appointment slot for 3 minutes pending customer confirmation.
    /// </summary>
    [Authorize(Roles = "Customer")]
    [HttpPost]
    [EndpointName("BookAppointment")]
    [EndpointSummary("Book (hold) an appointment")]
    [EndpointDescription("Reserves a time slot for 3 minutes (Pending) after checking holidays, working hours, and employee availability.")]
    [Consumes("application/json")]
    [ProducesResponseType<ApiResponse<AppointmentResponse>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<IActionResult> Book(
        [FromBody] CreateAppointmentRequest request,
        CancellationToken cancellationToken)
    {
        var customerId = User.GetActorId();
        if (customerId is null)
        {
            return Forbid();
        }

        var result = await appointmentService.BookAsync(customerId.Value, request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    /// <summary>
    /// Confirms a held (Pending) appointment within its 3-minute hold window.
    /// </summary>
    [Authorize(Roles = "Customer")]
    [HttpPatch("{id:guid}/confirm")]
    [EndpointName("ConfirmAppointment")]
    [EndpointSummary("Confirm a held appointment")]
    [EndpointDescription("Confirms a pending appointment within its 3-minute hold window.")]
    [ProducesResponseType<ApiResponse<AppointmentResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<ActionResult<AppointmentResponse>> Confirm(
        Guid id,
        CancellationToken cancellationToken)
    {
        var customerId = User.GetActorId();
        if (customerId is null)
        {
            return Forbid();
        }

        var result = await appointmentService.ConfirmAsync(customerId.Value, id, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Cancels a pending or confirmed appointment belonging to the authenticated customer.
    /// </summary>
    [Authorize(Roles = "Customer")]
    [HttpPatch("{id:guid}/cancel")]
    [EndpointName("CancelAppointment")]
    [EndpointSummary("Cancel my appointment")]
    [EndpointDescription("Cancels a pending or confirmed appointment owned by the authenticated customer.")]
    [ProducesResponseType<ApiResponse<AppointmentResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<AppointmentResponse>> Cancel(
        Guid id,
        CancellationToken cancellationToken)
    {
        var customerId = User.GetActorId();
        if (customerId is null)
        {
            return Forbid();
        }

        var result = await appointmentService.CancelAsync(customerId.Value, id, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Lists all appointments belonging to the authenticated customer.
    /// </summary>
    [Authorize(Roles = "Customer")]
    [HttpGet("my")]
    [EndpointName("GetMyAppointments")]
    [EndpointSummary("Get my appointments")]
    [EndpointDescription("Returns all appointments booked by the authenticated customer.")]
    [ProducesResponseType<ApiResponse<List<AppointmentResponse>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<AppointmentResponse>>> GetMyAppointments(CancellationToken cancellationToken)
    {
        var customerId = User.GetActorId();
        if (customerId is null)
        {
            return Forbid();
        }

        var result = await appointmentService.GetMyAppointmentsAsync(customerId.Value, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Lists appointments for the authenticated provider or employee's provider.
    /// </summary>
    [Authorize(Roles = "Provider,Employee")]
    [HttpGet("provider")]
    [EndpointName("GetProviderAppointments")]
    [EndpointSummary("List provider appointments")]
    [EndpointDescription("Returns appointments for the staff member's provider with optional date and status filters.")]
    [ProducesResponseType<ApiResponse<List<AppointmentResponse>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<AppointmentResponse>>> GetProviderAppointments(
        [FromQuery] DateOnly? date = null,
        [FromQuery] AppointmentStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        var providerId = await ResolveProviderIdAsync(cancellationToken);
        if (providerId is null)
        {
            return Forbid();
        }

        var result = await appointmentService.GetProviderAppointmentsAsync(providerId.Value, date, status, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Updates the status of a provider appointment (Confirmed, InProgress, Completed, NoShow, Cancelled).
    /// </summary>
    [Authorize(Roles = "Provider,Employee")]
    [HttpPatch("{id:guid}/status")]
    [EndpointName("UpdateAppointmentStatus")]
    [EndpointSummary("Update appointment status")]
    [EndpointDescription("Updates an appointment's status for the staff member's provider.")]
    [Consumes("application/json")]
    [ProducesResponseType<ApiResponse<AppointmentResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<AppointmentResponse>> UpdateStatus(
        Guid id,
        [FromBody] UpdateAppointmentStatusRequest request,
        CancellationToken cancellationToken)
    {
        var providerId = await ResolveProviderIdAsync(cancellationToken);
        if (providerId is null)
        {
            return Forbid();
        }

        var result = await appointmentService.UpdateStatusAsync(providerId.Value, id, request.Status, cancellationToken);
        return Ok(result);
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
