using QueueFlow.Features.Dashboard.DTOs;

namespace QueueFlow.Features.Dashboard.Services;

public interface IDashboardService
{
    Task<DashboardSummaryResponse> GetProviderSummaryAsync(
        Guid providerId,
        DateOnly? fromDate = null,
        DateOnly? toDate = null,
        CancellationToken cancellationToken = default);
}
