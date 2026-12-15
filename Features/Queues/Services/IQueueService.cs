using QueueFlow.Features.Queues.DTOs;
using QueueFlow.Features.Queues.Enums;

namespace QueueFlow.Features.Queues.Services;

public interface IQueueService
{
    Task<QueueResponse> CreateAsync(
        Guid providerId,
        CreateQueueRequest request,
        CancellationToken cancellationToken = default);

    Task<List<QueueResponse>> GetByProviderAsync(
        Guid providerId,
        DateOnly? date = null,
        CancellationToken cancellationToken = default);

    Task<QueueResponse> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<QueueResponse> UpdateStatusAsync(
        Guid providerId,
        Guid queueId,
        QueueStatus status,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        Guid providerId,
        Guid queueId,
        CancellationToken cancellationToken = default);
}
