using Microsoft.EntityFrameworkCore;
using QueueFlow.Common.Exceptions;
using QueueFlow.Data;
using QueueFlow.Features.Queues.Enums;
using QueueFlow.Features.Tickets.DTOs;
using QueueFlow.Features.Tickets.Entities;
using QueueFlow.Features.Tickets.Enums;
using QueueFlow.Features.Tickets.Mappings;

namespace QueueFlow.Features.Tickets.Services;

public class CustomerTicketService(
    QueueFlowDbContext context,
    ILogger<CustomerTicketService> logger) : ICustomerTicketService
{
    private const int MaxConcurrencyRetries = 3;

    public async Task<TicketResponse> JoinQueueAsync(
        Guid customerId,
        Guid queueId,
        CancellationToken cancellationToken = default)
    {
        for (var attempt = 1; attempt <= MaxConcurrencyRetries; attempt++)
        {
            var queue = await context.Queues
                .Include(q => q.Service)
                .FirstOrDefaultAsync(q => q.Id == queueId, cancellationToken);

            if (queue is null)
            {
                throw new NotFoundException($"Queue with ID '{queueId}' was not found.");
            }

            if (queue.Status != QueueStatus.Open)
            {
                throw new BadRequestException($"Cannot join this queue because its status is '{queue.Status}'.");
            }

            var hasActiveTicket = await context.QueueTickets
                .AnyAsync(
                    t => t.QueueId == queueId &&
                         t.CustomerId == customerId &&
                         (t.Status == TicketStatus.Waiting ||
                          t.Status == TicketStatus.Called ||
                          t.Status == TicketStatus.InProgress),
                    cancellationToken);

            if (hasActiveTicket)
            {
                throw new ConflictException("You already have an active ticket in this queue.");
            }

            if (queue.MaxCapacity.HasValue && queue.CurrentTicketNumber >= queue.MaxCapacity.Value)
            {
                throw new BadRequestException("This queue has reached its maximum capacity.");
            }

            queue.CurrentTicketNumber++;

            var ticket = new QueueTicket
            {
                QueueId = queue.Id,
                CustomerId = customerId,
                TicketNumber = queue.CurrentTicketNumber,
                Status = TicketStatus.Waiting,
                CreatedAt = DateTime.UtcNow
            };

            context.QueueTickets.Add(ticket);

            try
            {
                await context.SaveChangesAsync(cancellationToken);

                var peopleAhead = await CountPeopleAheadAsync(queue.Id, ticket.TicketNumber, cancellationToken);

                logger.LogInformation(
                    "Ticket #{TicketNumber} issued in QueueId: {QueueId} for CustomerId: {CustomerId}",
                    ticket.TicketNumber,
                    queue.Id,
                    customerId);

                return ticket.ToResponse(queue.Name, peopleAhead, queue.Service.DurationInMinutes);
            }
            catch (DbUpdateConcurrencyException) when (attempt < MaxConcurrencyRetries)
            {
                logger.LogWarning(
                    "Concurrency conflict while joining QueueId: {QueueId}. Retrying attempt {Attempt}/{Max}.",
                    queueId,
                    attempt,
                    MaxConcurrencyRetries);

                context.ChangeTracker.Clear();
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new ConflictException("The queue is currently busy. Please try again.");
            }
        }

        throw new ConflictException("The queue is currently busy. Please try again.");
    }

    public async Task<List<TicketResponse>> GetMyTicketsAsync(
        Guid customerId,
        CancellationToken cancellationToken = default)
    {
        var tickets = await context.QueueTickets
            .AsNoTracking()
            .Include(t => t.Queue)
                .ThenInclude(q => q.Service)
            .Where(t => t.CustomerId == customerId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);

        var responses = new List<TicketResponse>(tickets.Count);

        foreach (var ticket in tickets)
        {
            var peopleAhead = ticket.Status == TicketStatus.Waiting
                ? await CountPeopleAheadAsync(ticket.QueueId, ticket.TicketNumber, cancellationToken)
                : 0;

            responses.Add(ticket.ToResponse(
                ticket.Queue.Name,
                peopleAhead,
                ticket.Queue.Service.DurationInMinutes));
        }

        return responses;
    }

    public async Task<TicketResponse> CancelAsync(
        Guid customerId,
        Guid ticketId,
        CancellationToken cancellationToken = default)
    {
        var ticket = await context.QueueTickets
            .Include(t => t.Queue)
                .ThenInclude(q => q.Service)
            .FirstOrDefaultAsync(t => t.Id == ticketId && t.CustomerId == customerId, cancellationToken);

        if (ticket is null)
        {
            throw new NotFoundException($"Ticket with ID '{ticketId}' was not found.");
        }

        if (ticket.Status != TicketStatus.Waiting)
        {
            throw new BadRequestException("Only waiting tickets can be cancelled.");
        }

        ticket.Status = TicketStatus.Cancelled;
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Ticket {TicketId} cancelled by CustomerId: {CustomerId}", ticketId, customerId);

        return ticket.ToResponse(ticket.Queue.Name, 0, ticket.Queue.Service.DurationInMinutes);
    }

    private Task<int> CountPeopleAheadAsync(Guid queueId, int ticketNumber, CancellationToken cancellationToken)
    {
        return context.QueueTickets
            .AsNoTracking()
            .CountAsync(
                t => t.QueueId == queueId &&
                     t.Status == TicketStatus.Waiting &&
                     t.TicketNumber < ticketNumber,
                cancellationToken);
    }
}
