using QueueFlow.Features.Queues.Enums;

namespace QueueFlow.Features.Queues.DTOs;

public class UpdateQueueStatusRequest
{
    public QueueStatus Status { get; set; }
}
