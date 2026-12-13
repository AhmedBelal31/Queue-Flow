using QueueFlow.Features.Appointments.Entities;

namespace QueueFlow.Features.Customers.Entities;

public class Customer
{
    public Guid Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Property
    public ICollection<Appointment> Appointments { get; set; }
        = new List<Appointment>();
}