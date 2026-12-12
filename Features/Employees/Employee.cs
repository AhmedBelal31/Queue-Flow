using QueueFlow.Features.Appointments;
using QueueFlow.Features.Providers;
using QueueFlow.Features.Providers.Data.Entity;

namespace QueueFlow.Features.Employees;

public class Employee
{
    public Guid Id { get; set; }

    public Guid ProviderId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string JobTitle { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    // Navigation Properties
    public Provider Provider { get; set; } = null!;

    public ICollection<Appointment> Appointments { get; set; }
        = new List<Appointment>();
}