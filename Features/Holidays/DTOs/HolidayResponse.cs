namespace QueueFlow.Features.Holidays.DTOs;

public class HolidayResponse
{
    public Guid Id { get; set; }

    public Guid ProviderId { get; set; }

    public DateOnly Date { get; set; }

    public string Reason { get; set; } = string.Empty;
}
