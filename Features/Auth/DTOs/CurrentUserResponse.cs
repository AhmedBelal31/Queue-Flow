namespace QueueFlow.Features.Auth.DTOs;

public class CurrentUserResponse
{
    public Guid UserId { get; set; }

    public Guid? ActorId { get; set; }

    public Guid? ProviderId { get; set; }

    public string Email { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? DisplayName { get; set; }

    public string? PhoneNumber { get; set; }
}
