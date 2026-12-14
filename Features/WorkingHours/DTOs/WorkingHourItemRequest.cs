namespace QueueFlow.Features.WorkingHours.DTOs;

public class WorkingHourItemRequest
{
    public DayOfWeek DayOfWeek { get; set; }

    public TimeOnly OpenTime { get; set; }

    public TimeOnly CloseTime { get; set; }

    public bool IsClosed { get; set; }
}
