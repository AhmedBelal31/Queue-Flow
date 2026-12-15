using QueueFlow.Features.Appointments.Entities;
using QueueFlow.Features.Auth.Entities;
using QueueFlow.Features.Providers.Entities;
using QueueFlow.Features.Tickets.Entities;

namespace QueueFlow.Features.Employees.Entities;

public class Employee
{
    public Guid Id { get; set; }

    public Guid? UserId { get; set; }

    public Guid ProviderId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string JobTitle { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    // Navigation Properties
    public User? User { get; set; }

    public Provider Provider { get; set; } = null!;

    public ICollection<Appointment> Appointments { get; set; }
        = new List<Appointment>();

    public ICollection<QueueTicket> ServedTickets { get; set; }
        = new List<QueueTicket>();
}