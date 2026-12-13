using QueueFlow.Features.Auth.Entities;

namespace QueueFlow.Features.Auth.Services;

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) GenerateToken(User user, Guid? actorId = null);
}
