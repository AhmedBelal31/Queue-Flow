using QueueFlow.Features.WorkingHours.DTOs;

namespace QueueFlow.Features.WorkingHours.Services;

public interface IWorkingHoursService
{
    Task<List<WorkingHourResponse>> GetByProviderAsync(
        Guid providerId,
        CancellationToken cancellationToken = default);

    Task<List<WorkingHourResponse>> UpsertAsync(
        Guid providerId,
        UpsertWorkingHoursRequest request,
        CancellationToken cancellationToken = default);
}
