using QueueFlow.Features.Auth.DTOs;

namespace QueueFlow.Features.Auth.Services;

public interface IAuthService
{
    Task<AuthResponse> RegisterCustomerAsync(
        RegisterCustomerRequest request,
        CancellationToken cancellationToken = default);

    Task<AuthResponse> RegisterProviderAsync(
        RegisterProviderRequest request,
        CancellationToken cancellationToken = default);

    Task<AuthResponse> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default);

    Task<CurrentUserResponse> GetCurrentUserAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
}
