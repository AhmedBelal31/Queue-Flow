namespace QueueFlow.Features.WorkingHours.DTOs;

public class UpsertWorkingHoursRequest
{
    public List<WorkingHourItemRequest> Days { get; set; } = [];
}
