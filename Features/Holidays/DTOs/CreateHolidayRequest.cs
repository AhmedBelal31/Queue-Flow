namespace QueueFlow.Features.Holidays.DTOs;

public class CreateHolidayRequest
{
    public DateOnly Date { get; set; }

    public string Reason { get; set; } = string.Empty;
}
