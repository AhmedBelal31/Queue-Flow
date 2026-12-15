namespace QueueFlow.Features.Tickets.DTOs;

public class TicketResponse
{
    public Guid Id { get; set; }

    public Guid QueueId { get; set; }

    public string QueueName { get; set; } = string.Empty;

    public Guid CustomerId { get; set; }

    public Guid? ServedByEmployeeId { get; set; }

    public int TicketNumber { get; set; }

    public string Status { get; set; } = string.Empty;

    public int PeopleAhead { get; set; }

    public int EstimatedWaitMinutes { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? CalledAt { get; set; }

    public DateTime? CompletedAt { get; set; }
}
