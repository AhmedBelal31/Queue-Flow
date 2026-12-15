namespace QueueFlow.Features.Queues.DTOs;

public class CreateQueueRequest
{
    public Guid ServiceId { get; set; }

    public string Name { get; set; } = string.Empty;

    public DateOnly QueueDate { get; set; }

    public int? MaxCapacity { get; set; }
}
