using QueueFlow.Features.Tickets.DTOs;
using QueueFlow.Features.Tickets.Entities;

namespace QueueFlow.Features.Tickets.Mappings;

public static class TicketMappingExtensions
{
    public static TicketResponse ToResponse(
        this QueueTicket ticket,
        string queueName,
        int peopleAhead,
        int serviceDurationMinutes)
    {
        return new TicketResponse
        {
            Id = ticket.Id,
            QueueId = ticket.QueueId,
            QueueName = queueName,
            CustomerId = ticket.CustomerId,
            ServedByEmployeeId = ticket.ServedByEmployeeId,
            TicketNumber = ticket.TicketNumber,
            Status = ticket.Status.ToString(),
            PeopleAhead = peopleAhead,
            EstimatedWaitMinutes = peopleAhead * serviceDurationMinutes,
            CreatedAt = ticket.CreatedAt,
            CalledAt = ticket.CalledAt,
            CompletedAt = ticket.CompletedAt
        };
    }
}
