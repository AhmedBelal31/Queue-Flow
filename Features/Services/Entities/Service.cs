using QueueFlow.Features.Appointments.Entities;
using QueueFlow.Features.Providers.Entities;
using QueueFlow.Features.Queues.Entities;

namespace QueueFlow.Features.Services.Entities;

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

    public ICollection<Queue> Queues { get; set; }
        = new List<Queue>();
}