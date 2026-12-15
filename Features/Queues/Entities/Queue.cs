using QueueFlow.Features.Providers.Entities;
using QueueFlow.Features.Queues.Enums;
using QueueFlow.Features.Services.Entities;
using QueueFlow.Features.Tickets.Entities;

namespace QueueFlow.Features.Queues.Entities;

public class Queue
{
    public Guid Id { get; set; }

    public Guid ProviderId { get; set; }

    public Guid ServiceId { get; set; }

    public string Name { get; set; } = string.Empty;

    public DateOnly QueueDate { get; set; }

    public QueueStatus Status { get; set; } = QueueStatus.Open;

    public int? MaxCapacity { get; set; }

    public int CurrentTicketNumber { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public byte[] RowVersion { get; set; } = [];

    public Provider Provider { get; set; } = null!;

    public Service Service { get; set; } = null!;

    public ICollection<QueueTicket> Tickets { get; set; } = new List<QueueTicket>();
}
