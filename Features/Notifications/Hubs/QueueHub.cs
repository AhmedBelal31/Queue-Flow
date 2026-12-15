using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using QueueFlow.Common.Extensions;

namespace QueueFlow.Features.Notifications.Hubs;

[Authorize]
public class QueueHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        var userId = Context.User?.GetUserId();
        if (userId.HasValue)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, GetUserGroup(userId.Value));
        }

        await base.OnConnectedAsync();
    }

    public Task JoinQueueGroup(Guid queueId)
    {
        return Groups.AddToGroupAsync(Context.ConnectionId, GetQueueGroup(queueId));
    }

    public Task LeaveQueueGroup(Guid queueId)
    {
        return Groups.RemoveFromGroupAsync(Context.ConnectionId, GetQueueGroup(queueId));
    }

    public static string GetUserGroup(Guid userId) => $"user-{userId}";

    public static string GetQueueGroup(Guid queueId) => $"queue-{queueId}";
}
