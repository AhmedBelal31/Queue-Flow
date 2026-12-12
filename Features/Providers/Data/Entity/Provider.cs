using QueueFlow.Features.Employees;
using QueueFlow.Features.Services;

namespace QueueFlow.Features.Providers.Data.Entity;

public class Provider
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;
    
    
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Property
    public ICollection<Service> Services { get; set; } = new List<Service>();

    public ICollection<Employee> Employees { get; set; }
        = new List<Employee>();

}