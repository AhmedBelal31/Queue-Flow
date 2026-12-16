namespace QueueFlow.Features.Queues.DTOs;

public class QueueResponse
{
    public Guid Id { get; set; }

    public Guid ProviderId { get; set; }

    public Guid ServiceId { get; set; }

    public string ServiceName { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public DateOnly QueueDate { get; set; }

    public string Status { get; set; } = string.Empty;

    public int? MaxCapacity { get; set; }

    public int CurrentTicketNumber { get; set; }

    public int WaitingCount { get; set; }

    public DateTime CreatedAt { get; set; }
}
