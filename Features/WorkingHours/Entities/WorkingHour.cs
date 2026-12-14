using QueueFlow.Features.Providers.Entities;

namespace QueueFlow.Features.WorkingHours.Entities;

public class WorkingHour
{
    public Guid Id { get; set; }

    public Guid ProviderId { get; set; }

    public DayOfWeek DayOfWeek { get; set; }

    public TimeOnly OpenTime { get; set; }

    public TimeOnly CloseTime { get; set; }

    public bool IsClosed { get; set; }

    public Provider Provider { get; set; } = null!;
}
