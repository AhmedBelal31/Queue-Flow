namespace QueueFlow.Features.Notifications.Services;

public interface IFcmPushService
{
    Task SendAsync(
        IReadOnlyList<string> tokens,
        string title,
        string body,
        Dictionary<string, string>? data = null,
        CancellationToken cancellationToken = default);
}
