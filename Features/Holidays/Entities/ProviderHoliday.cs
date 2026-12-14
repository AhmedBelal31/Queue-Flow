using QueueFlow.Features.Providers.Entities;

namespace QueueFlow.Features.Holidays.Entities;

public class ProviderHoliday
{
    public Guid Id { get; set; }

    public Guid ProviderId { get; set; }

    public DateOnly Date { get; set; }

    public string Reason { get; set; } = string.Empty;

    public Provider Provider { get; set; } = null!;
}
