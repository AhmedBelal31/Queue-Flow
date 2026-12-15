using QueueFlow.Features.Auth.Entities;

namespace QueueFlow.Features.Notifications.Entities;

public class UserDeviceToken
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public string FcmToken { get; set; } = string.Empty;

    public string Platform { get; set; } = string.Empty;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
}
