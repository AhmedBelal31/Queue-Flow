using Microsoft.EntityFrameworkCore;
using QueueFlow.Common.Exceptions;
using QueueFlow.Data;
using QueueFlow.Features.Appointments.Enums;
using QueueFlow.Features.Notifications.Services;
using QueueFlow.Features.Tickets.DTOs;
using QueueFlow.Features.Tickets.Enums;
using QueueFlow.Features.Tickets.Mappings;

namespace QueueFlow.Features.Tickets.Services;

public class StaffTicketService(
    QueueFlowDbContext context,
    INotificationService notificationService,
    ILogger<StaffTicketService> logger) : IStaffTicketService
{
    private const int MaxConcurrencyRetries = 3;

    public async Task<TicketResponse> CallNextAsync(
        Guid providerId,
        Guid? employeeId,
        Guid queueId,
        CancellationToken cancellationToken = default)
    {
        for (var attempt = 1; attempt <= MaxConcurrencyRetries; attempt++)
        {
            var queue = await context.Queues
                .AsNoTracking()
                .Include(q => q.Service)
                .FirstOrDefaultAsync(q => q.Id == queueId && q.ProviderId == providerId, cancellationToken);

            if (queue is null)
            {
                throw new NotFoundException($"Queue with ID '{queueId}' was not found.");
            }

            var nextTicket = await context.QueueTickets
                .Include(t => t.Customer)
                .Where(t => t.QueueId == queueId && t.Status == TicketStatus.Waiting)
                .OrderBy(t => t.TicketNumber)
                .FirstOrDefaultAsync(cancellationToken);

            if (nextTicket is null)
            {
                throw new NotFoundException("There are no waiting tickets in this queue.");
            }

            nextTicket.Status = TicketStatus.Called;
            nextTicket.CalledAt = DateTime.UtcNow;
            nextTicket.ServedByEmployeeId = employeeId;

            try
            {
                await context.SaveChangesAsync(cancellationToken);

                logger.LogInformation(
                    "Ticket #{TicketNumber} called in QueueId: {QueueId} by EmployeeId: {EmployeeId}",
                    nextTicket.TicketNumber,
                    queueId,
                    employeeId);

                var response = nextTicket.ToResponse(queue.Name, 0, queue.Service.DurationInMinutes);

                await notificationService.SendToUserAsync(
                    nextTicket.Customer.UserId,
                    "It's your turn!",
                    $"Ticket #{nextTicket.TicketNumber} has been called for {queue.Name}.",
                    new Dictionary<string, string>
                    {
                        ["type"] = "TicketCalled",
                        ["queueId"] = queueId.ToString(),
                        ["ticketId"] = nextTicket.Id.ToString(),
                        ["ticketNumber"] = nextTicket.TicketNumber.ToString()
                    },
                    cancellationToken);

                await notificationService.NotifyQueueGroupAsync(
                    queueId,
                    "TicketCalled",
                    response,
                    cancellationToken);

                return response;
            }
            catch (DbUpdateConcurrencyException) when (attempt < MaxConcurrencyRetries)
            {
                logger.LogWarning(
                    "Concurrency conflict on CallNext for QueueId: {QueueId}. Retrying attempt {Attempt}/{Max}.",
                    queueId,
                    attempt,
                    MaxConcurrencyRetries);

                context.ChangeTracker.Clear();
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new ConflictException("Another staff member just called this ticket. Please try again.");
            }
        }

        throw new ConflictException("Another staff member just called this ticket. Please try again.");
    }

    public async Task<TicketResponse> StartAsync(
        Guid providerId,
        Guid ticketId,
        CancellationToken cancellationToken = default)
    {
        var ticket = await context.QueueTickets
            .Include(t => t.Queue)
                .ThenInclude(q => q.Service)
            .FirstOrDefaultAsync(t => t.Id == ticketId && t.Queue.ProviderId == providerId, cancellationToken);

        if (ticket is null)
        {
            throw new NotFoundException($"Ticket with ID '{ticketId}' was not found.");
        }

        if (ticket.Status != TicketStatus.Called)
        {
            throw new BadRequestException("Only called tickets can be started.");
        }

        ticket.Status = TicketStatus.InProgress;
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Ticket {TicketId} started (InProgress).", ticketId);

        return ticket.ToResponse(ticket.Queue.Name, 0, ticket.Queue.Service.DurationInMinutes);
    }

    public Task<TicketResponse> CompleteAsync(
        Guid providerId,
        Guid ticketId,
        CancellationToken cancellationToken = default)
    {
        return TransitionTicketAsync(providerId, ticketId, TicketStatus.Completed, cancellationToken);
    }

    public Task<TicketResponse> MarkNoShowAsync(
        Guid providerId,
        Guid ticketId,
        CancellationToken cancellationToken = default)
    {
        return TransitionTicketAsync(providerId, ticketId, TicketStatus.NoShow, cancellationToken);
    }

    public async Task<TicketResponse> ReassignAsync(
        Guid providerId,
        Guid ticketId,
        Guid newEmployeeId,
        CancellationToken cancellationToken = default)
    {
        var ticket = await context.QueueTickets
            .Include(t => t.Queue)
                .ThenInclude(q => q.Service)
            .FirstOrDefaultAsync(t => t.Id == ticketId && t.Queue.ProviderId == providerId, cancellationToken);

        if (ticket is null)
        {
            throw new NotFoundException($"Ticket with ID '{ticketId}' was not found.");
        }

        if (ticket.Status != TicketStatus.InProgress)
        {
            throw new BadRequestException("Only in-progress tickets can be reassigned.");
        }

        var employeeExists = await context.Employees
            .AnyAsync(e => e.Id == newEmployeeId && e.ProviderId == providerId && e.IsActive, cancellationToken);

        if (!employeeExists)
        {
            throw new NotFoundException($"Active employee with ID '{newEmployeeId}' was not found for this provider.");
        }

        var isEmployeeBusyWithTicket = await context.QueueTickets
            .AnyAsync(
                t => t.ServedByEmployeeId == newEmployeeId &&
                     t.Status == TicketStatus.InProgress &&
                     t.Id != ticketId,
                cancellationToken);

        var isEmployeeBusyWithAppointment = await context.Appointments
            .AnyAsync(
                a => a.ServedByEmployeeId == newEmployeeId &&
                     a.Status == AppointmentStatus.InProgress,
                cancellationToken);

        if (isEmployeeBusyWithTicket || isEmployeeBusyWithAppointment)
        {
            throw new ConflictException("The selected employee is currently busy serving another customer.");
        }

        ticket.ServedByEmployeeId = newEmployeeId;
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Ticket {TicketId} reassigned to EmployeeId: {EmployeeId}",
            ticketId,
            newEmployeeId);

        return ticket.ToResponse(ticket.Queue.Name, 0, ticket.Queue.Service.DurationInMinutes);
    }

    private async Task<TicketResponse> TransitionTicketAsync(
        Guid providerId,
        Guid ticketId,
        TicketStatus targetStatus,
        CancellationToken cancellationToken)
    {
        var ticket = await context.QueueTickets
            .Include(t => t.Queue)
                .ThenInclude(q => q.Service)
            .FirstOrDefaultAsync(t => t.Id == ticketId && t.Queue.ProviderId == providerId, cancellationToken);

        if (ticket is null)
        {
            throw new NotFoundException($"Ticket with ID '{ticketId}' was not found.");
        }

        var isAllowed = targetStatus == TicketStatus.NoShow
            ? ticket.Status is TicketStatus.Called or TicketStatus.InProgress
            : ticket.Status == TicketStatus.InProgress;

        if (!isAllowed)
        {
            throw new BadRequestException($"Ticket in status '{ticket.Status}' cannot be marked as '{targetStatus}'.");
        }

        ticket.Status = targetStatus;
        ticket.CompletedAt = DateTime.UtcNow;

        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Ticket {TicketId} transitioned to {Status}", ticketId, targetStatus);

        return ticket.ToResponse(ticket.Queue.Name, 0, ticket.Queue.Service.DurationInMinutes);
    }
}
