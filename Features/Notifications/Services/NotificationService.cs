using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using QueueFlow.Common.Exceptions;
using QueueFlow.Data;
using QueueFlow.Features.Notifications.DTOs;
using QueueFlow.Features.Notifications.Entities;
using QueueFlow.Features.Notifications.Hubs;

namespace QueueFlow.Features.Notifications.Services;

public class NotificationService(
    QueueFlowDbContext context,
    IHubContext<QueueHub> hubContext,
    IFcmPushService fcmPushService) : INotificationService
{
    public async Task SendToUserAsync(
        Guid userId,
        string title,
        string message,
        Dictionary<string, string>? data = null,
        CancellationToken cancellationToken = default)
    {
        var notification = new Notification
        {
            UserId = userId,
            Title = title,
            Message = message,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };

        context.Notifications.Add(notification);
        await context.SaveChangesAsync(cancellationToken);

        // 1. Real-time push via SignalR
        await hubContext.Clients
            .Group(QueueHub.GetUserGroup(userId))
            .SendAsync("ReceiveNotification", new NotificationResponse
            {
                Id = notification.Id,
                Title = notification.Title,
                Message = notification.Message,
                IsRead = notification.IsRead,
                CreatedAt = notification.CreatedAt
            }, cancellationToken);

        // 2. Mobile/Web push via Firebase FCM
        var tokens = await context.UserDeviceTokens
            .AsNoTracking()
            .Where(d => d.UserId == userId)
            .Select(d => d.FcmToken)
            .ToListAsync(cancellationToken);

        if (tokens.Count > 0)
        {
            await fcmPushService.SendAsync(tokens, title, message, data, cancellationToken);
        }
    }

    public Task NotifyQueueGroupAsync(
        Guid queueId,
        string eventName,
        object payload,
        CancellationToken cancellationToken = default)
    {
        return hubContext.Clients
            .Group(QueueHub.GetQueueGroup(queueId))
            .SendAsync(eventName, payload, cancellationToken);
    }

    public async Task<List<NotificationResponse>> GetMyNotificationsAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await context.Notifications
            .AsNoTracking()
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Take(50)
            .Select(n => new NotificationResponse
            {
                Id = n.Id,
                Title = n.Title,
                Message = n.Message,
                IsRead = n.IsRead,
                CreatedAt = n.CreatedAt
            })
            .ToListAsync(cancellationToken);
    }

    public async Task MarkAsReadAsync(
        Guid userId,
        Guid notificationId,
        CancellationToken cancellationToken = default)
    {
        var notification = await context.Notifications
            .FirstOrDefaultAsync(n => n.Id == notificationId && n.UserId == userId, cancellationToken);

        if (notification is null)
        {
            throw new NotFoundException($"Notification with ID '{notificationId}' was not found.");
        }

        notification.IsRead = true;
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task RegisterDeviceTokenAsync(
        Guid userId,
        RegisterDeviceTokenRequest request,
        CancellationToken cancellationToken = default)
    {
        var tokenValue = request.FcmToken.Trim();

        var existing = await context.UserDeviceTokens
            .FirstOrDefaultAsync(d => d.UserId == userId && d.FcmToken == tokenValue, cancellationToken);

        if (existing is not null)
        {
            existing.Platform = request.Platform.Trim();
            existing.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            context.UserDeviceTokens.Add(new UserDeviceToken
            {
                UserId = userId,
                FcmToken = tokenValue,
                Platform = request.Platform.Trim(),
                UpdatedAt = DateTime.UtcNow
            });
        }

        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveDeviceTokenAsync(
        Guid userId,
        string fcmToken,
        CancellationToken cancellationToken = default)
    {
        var tokenValue = fcmToken.Trim();
        var existing = await context.UserDeviceTokens
            .FirstOrDefaultAsync(d => d.UserId == userId && d.FcmToken == tokenValue, cancellationToken);

        if (existing is not null)
        {
            context.UserDeviceTokens.Remove(existing);
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
