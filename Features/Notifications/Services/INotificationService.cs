using QueueFlow.Features.Notifications.DTOs;

namespace QueueFlow.Features.Notifications.Services;

public interface INotificationService
{
    Task SendToUserAsync(
        Guid userId,
        string title,
        string message,
        Dictionary<string, string>? data = null,
        CancellationToken cancellationToken = default);

    Task NotifyQueueGroupAsync(
        Guid queueId,
        string eventName,
        object payload,
        CancellationToken cancellationToken = default);

    Task<List<NotificationResponse>> GetMyNotificationsAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task MarkAsReadAsync(
        Guid userId,
        Guid notificationId,
        CancellationToken cancellationToken = default);

    Task RegisterDeviceTokenAsync(
        Guid userId,
        RegisterDeviceTokenRequest request,
        CancellationToken cancellationToken = default);

    Task RemoveDeviceTokenAsync(
        Guid userId,
        string fcmToken,
        CancellationToken cancellationToken = default);
}
