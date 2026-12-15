using QueueFlow.Features.Auth.Entities;
using QueueFlow.Features.Employees.Entities;
using QueueFlow.Features.Holidays.Entities;
using QueueFlow.Features.Queues.Entities;
using QueueFlow.Features.Services.Entities;
using QueueFlow.Features.WorkingHours.Entities;

namespace QueueFlow.Features.Providers.Entities;

public class Provider
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;
    
    
    public bool IsActive { get; set; } = true;

    public int NoShowTimeoutMinutes { get; set; } = 2;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Property
    public User User { get; set; } = null!;

    public ICollection<Service> Services { get; set; } = new List<Service>();

    public ICollection<Employee> Employees { get; set; }
        = new List<Employee>();

    public ICollection<WorkingHour> WorkingHours { get; set; }
        = new List<WorkingHour>();

    public ICollection<ProviderHoliday> Holidays { get; set; }
        = new List<ProviderHoliday>();

    public ICollection<Queue> Queues { get; set; }
        = new List<Queue>();
}