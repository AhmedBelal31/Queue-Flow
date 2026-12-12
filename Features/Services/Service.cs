using QueueFlow.Features.Appointments;
using QueueFlow.Features.Providers;
using QueueFlow.Features.Providers.Data.Entity;

namespace QueueFlow.Features.Services;

public class Service
{
    public Guid Id { get; set; }

    public Guid ProviderId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int DurationInMinutes { get; set; }

    public bool IsActive { get; set; } = true;

    // Navigation Property
    public Provider Provider { get; set; } = null!;
    
    public ICollection<Appointment> Appointments { get; set; }
        = new List<Appointment>();
}