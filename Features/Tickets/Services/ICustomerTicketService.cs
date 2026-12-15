using QueueFlow.Features.Tickets.DTOs;

namespace QueueFlow.Features.Tickets.Services;

public interface ICustomerTicketService
{
    Task<TicketResponse> JoinQueueAsync(
        Guid customerId,
        Guid queueId,
        CancellationToken cancellationToken = default);

    Task<List<TicketResponse>> GetMyTicketsAsync(
        Guid customerId,
        CancellationToken cancellationToken = default);

    Task<TicketResponse> CancelAsync(
        Guid customerId,
        Guid ticketId,
        CancellationToken cancellationToken = default);
}
