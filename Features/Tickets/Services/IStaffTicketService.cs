using QueueFlow.Features.Tickets.DTOs;

namespace QueueFlow.Features.Tickets.Services;

public interface IStaffTicketService
{
    Task<TicketResponse> CallNextAsync(
        Guid providerId,
        Guid? employeeId,
        Guid queueId,
        CancellationToken cancellationToken = default);

    Task<TicketResponse> StartAsync(
        Guid providerId,
        Guid ticketId,
        CancellationToken cancellationToken = default);

    Task<TicketResponse> CompleteAsync(
        Guid providerId,
        Guid ticketId,
        CancellationToken cancellationToken = default);

    Task<TicketResponse> MarkNoShowAsync(
        Guid providerId,
        Guid ticketId,
        CancellationToken cancellationToken = default);

    Task<TicketResponse> ReassignAsync(
        Guid providerId,
        Guid ticketId,
        Guid newEmployeeId,
        CancellationToken cancellationToken = default);
}
