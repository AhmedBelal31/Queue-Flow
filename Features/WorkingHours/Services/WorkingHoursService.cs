using Microsoft.EntityFrameworkCore;
using QueueFlow.Data;
using QueueFlow.Features.WorkingHours.DTOs;
using QueueFlow.Features.WorkingHours.Entities;

namespace QueueFlow.Features.WorkingHours.Services;

public class WorkingHoursService(
    QueueFlowDbContext context,
    ILogger<WorkingHoursService> logger) : IWorkingHoursService
{
    public async Task<List<WorkingHourResponse>> GetByProviderAsync(
        Guid providerId,
        CancellationToken cancellationToken = default)
    {
        var items = await context.WorkingHours
            .AsNoTracking()
            .Where(w => w.ProviderId == providerId)
            .ToListAsync(cancellationToken);

        return SortAndMap(items);
    }

    public async Task<List<WorkingHourResponse>> UpsertAsync(
        Guid providerId,
        UpsertWorkingHoursRequest request,
        CancellationToken cancellationToken = default)
    {
        var existing = await context.WorkingHours
            .Where(w => w.ProviderId == providerId)
            .ToDictionaryAsync(w => w.DayOfWeek, cancellationToken);

        foreach (var item in request.Days)
        {
            if (existing.TryGetValue(item.DayOfWeek, out var entity))
            {
                entity.OpenTime = item.IsClosed ? TimeOnly.MinValue : item.OpenTime;
                entity.CloseTime = item.IsClosed ? TimeOnly.MinValue : item.CloseTime;
                entity.IsClosed = item.IsClosed;
            }
            else
            {
                var created = new WorkingHour
                {
                    ProviderId = providerId,
                    DayOfWeek = item.DayOfWeek,
                    OpenTime = item.IsClosed ? TimeOnly.MinValue : item.OpenTime,
                    CloseTime = item.IsClosed ? TimeOnly.MinValue : item.CloseTime,
                    IsClosed = item.IsClosed
                };

                context.WorkingHours.Add(created);
                existing[item.DayOfWeek] = created;
            }
        }

        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Updated working hours for ProviderId: {ProviderId}", providerId);

        return SortAndMap(existing.Values);
    }

    private static List<WorkingHourResponse> SortAndMap(IEnumerable<WorkingHour> items)
    {
        return items
            .OrderBy(w => ((int)w.DayOfWeek + 1) % 7) // Saturday (6) -> 0, Sunday (0) -> 1, ..., Friday (5) -> 6
            .Select(w => new WorkingHourResponse
            {
                Id = w.Id,
                DayOfWeek = w.DayOfWeek,
                DayName = w.DayOfWeek.ToString(),
                OpenTime = w.OpenTime,
                CloseTime = w.CloseTime,
                IsClosed = w.IsClosed
            })
            .ToList();
    }
}
