using QueueFlow.Features.Services.DTOs;

namespace QueueFlow.Features.Services.Services;

public interface IServicesService
{
    Task<ServiceResponse> CreateAsync(
        Guid providerId,
        CreateServiceRequest request,
        CancellationToken cancellationToken = default);

    Task<List<ServiceResponse>> GetByProviderAsync(
        Guid providerId,
        bool onlyActive = true,
        CancellationToken cancellationToken = default);

    Task<ServiceResponse> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<ServiceResponse> UpdateAsync(
        Guid providerId,
        Guid serviceId,
        UpdateServiceRequest request,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        Guid providerId,
        Guid serviceId,
        CancellationToken cancellationToken = default);
}
