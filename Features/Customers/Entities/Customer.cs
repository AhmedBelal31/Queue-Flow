using QueueFlow.Features.Appointments.Entities;
using QueueFlow.Features.Auth.Entities;
using QueueFlow.Features.Tickets.Entities;

namespace QueueFlow.Features.Customers.Entities;

public class Customer
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Property
    public User User { get; set; } = null!;

    public ICollection<Appointment> Appointments { get; set; }
        = new List<Appointment>();

    public ICollection<QueueTicket> Tickets { get; set; }
        = new List<QueueTicket>();
}