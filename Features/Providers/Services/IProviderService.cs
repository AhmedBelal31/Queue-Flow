namespace QueueFlow.Features.Providers.Services;

using QueueFlow.Features.Providers.DTOs;

public interface IProviderService
{
    Task<List<ProviderResponse>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<ProviderResponse?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);


    Task<ProviderResponse> CreateAsync(
        CreateProviderRequest request,
        CancellationToken cancellationToken = default);

    Task<ProviderResponse?> UpdateAsync(
        Guid id,
        UpdateProviderRequest request,
        CancellationToken cancellationToken = default);
    
    Task<bool> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}