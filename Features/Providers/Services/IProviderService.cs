namespace QueueFlow.Features.Providers.Services;

using QueueFlow.Features.Providers.DTOs;


using QueueFlow.Features.Providers.DTOs;


public interface IProviderService
{
    Task<ProviderResponse> CreateAsync(
        CreateProviderRequest request,
        CancellationToken cancellationToken = default);

    Task<PagedResponse<ProviderResponse>> GetAllAsync(
        ProviderQueryParameters parameters,
        CancellationToken cancellationToken = default);

    Task<ProviderResponse?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<ProviderResponse?> UpdateAsync(
        Guid id,
        UpdateProviderRequest request,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}
