using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QueueFlow.Common.Extensions;
using QueueFlow.Common.Responses;
using QueueFlow.Features.Notifications.DTOs;
using QueueFlow.Features.Notifications.Services;

namespace QueueFlow.Features.Notifications.Controllers;

/// <summary>
/// Manages in-app notifications and Firebase (FCM) device token registration.
/// </summary>
[Authorize]
[ApiController]
[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/[controller]")]
[Tags("Notifications")]
[Produces("application/json")]
public class NotificationsController(INotificationService notificationService) : ControllerBase
{
    /// <summary>
    /// Lists the authenticated user's latest notifications.
    /// </summary>
    [HttpGet]
    [EndpointName("GetMyNotifications")]
    [EndpointSummary("Get my notifications")]
    [EndpointDescription("Returns up to 50 latest notifications for the authenticated user.")]
    [ProducesResponseType<ApiResponse<List<NotificationResponse>>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<NotificationResponse>>> GetMyNotifications(CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        var result = await notificationService.GetMyNotificationsAsync(userId.Value, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Marks a notification as read.
    /// </summary>
    [HttpPatch("{id:guid}/read")]
    [EndpointName("MarkNotificationAsRead")]
    [EndpointSummary("Mark notification as read")]
    [EndpointDescription("Marks a specific notification belonging to the authenticated user as read.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<IActionResult> MarkAsRead(Guid id, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        await notificationService.MarkAsReadAsync(userId.Value, id, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Registers or refreshes a Firebase Cloud Messaging (FCM) device token for push notifications.
    /// </summary>
    [HttpPost("device-token")]
    [EndpointName("RegisterDeviceToken")]
    [EndpointSummary("Register FCM device token")]
    [EndpointDescription("Registers or updates an Android, iOS, or Web FCM device token for the authenticated user.")]
    [Consumes("application/json")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<IActionResult> RegisterDeviceToken(
        [FromBody] RegisterDeviceTokenRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        await notificationService.RegisterDeviceTokenAsync(userId.Value, request, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Removes a registered FCM device token (e.g. on logout).
    /// </summary>
    [HttpDelete("device-token")]
    [EndpointName("RemoveDeviceToken")]
    [EndpointSummary("Remove FCM device token")]
    [EndpointDescription("Unregisters an FCM device token for the authenticated user.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RemoveDeviceToken(
        [FromQuery] string fcmToken,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        await notificationService.RemoveDeviceTokenAsync(userId.Value, fcmToken, cancellationToken);
        return NoContent();
    }
}
