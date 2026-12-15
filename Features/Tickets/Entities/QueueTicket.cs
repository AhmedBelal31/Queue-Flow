using QueueFlow.Features.Customers.Entities;
using QueueFlow.Features.Employees.Entities;
using QueueFlow.Features.Queues.Entities;
using QueueFlow.Features.Tickets.Enums;

namespace QueueFlow.Features.Tickets.Entities;

public class QueueTicket
{
    public Guid Id { get; set; }

    public Guid QueueId { get; set; }

    public Guid CustomerId { get; set; }

    public Guid? ServedByEmployeeId { get; set; }

    public int TicketNumber { get; set; }

    public TicketStatus Status { get; set; } = TicketStatus.Waiting;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? CalledAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public byte[] RowVersion { get; set; } = [];

    public Queue Queue { get; set; } = null!;

    public Customer Customer { get; set; } = null!;

    public Employee? ServedByEmployee { get; set; }
}
