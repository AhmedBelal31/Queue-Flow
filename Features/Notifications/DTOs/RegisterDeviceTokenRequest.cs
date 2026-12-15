namespace QueueFlow.Features.Notifications.DTOs;

public class RegisterDeviceTokenRequest
{
    public string FcmToken { get; set; } = string.Empty;

    public string Platform { get; set; } = string.Empty;
}
