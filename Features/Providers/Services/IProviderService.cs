using QueueFlow.Common.Responses;
using QueueFlow.Features.Providers.DTOs;

namespace QueueFlow.Features.Providers.Services;



public interface IProviderService
{
    Task<ProviderResponse> CreateAsync(
        Guid userId,
        CreateProviderRequest request,
        CancellationToken cancellationToken = default);

    Task<PagedResponse<ProviderResponse>> GetAllAsync(
        ProviderQueryParameters parameters,
        CancellationToken cancellationToken = default);

    Task<ProviderResponse> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<ProviderResponse> UpdateAsync(
        Guid id,
        UpdateProviderRequest request,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}
