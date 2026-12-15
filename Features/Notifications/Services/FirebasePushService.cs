using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;
using Microsoft.Extensions.Options;
using QueueFlow.Features.Notifications.Options;

namespace QueueFlow.Features.Notifications.Services;

public class FirebasePushService : IFcmPushService
{
    private readonly ILogger<FirebasePushService> _logger;
    private readonly bool _isConfigured;

    public FirebasePushService(
        IOptions<FirebaseOptions> options,
        ILogger<FirebasePushService> logger)
    {
        _logger = logger;
        var credentialsPath = options.Value.CredentialsPath;

        if (string.IsNullOrWhiteSpace(credentialsPath) || !File.Exists(credentialsPath))
        {
            _logger.LogInformation("Firebase credentials not configured. FCM push delivery is disabled.");
            _isConfigured = false;
            return;
        }

        if (FirebaseApp.DefaultInstance is null)
        {
            FirebaseApp.Create(new AppOptions
            {
                Credential = GoogleCredential.FromFile(credentialsPath)
            });
        }

        _isConfigured = true;
    }

    public async Task SendAsync(
        IReadOnlyList<string> tokens,
        string title,
        string body,
        Dictionary<string, string>? data = null,
        CancellationToken cancellationToken = default)
    {
        if (!_isConfigured || tokens.Count == 0)
        {
            return;
        }

        var message = new MulticastMessage
        {
            Tokens = tokens,
            Notification = new FirebaseAdmin.Messaging.Notification
            {
                Title = title,
                Body = body
            },
            Data = data
        };

        try
        {
            var response = await FirebaseMessaging.DefaultInstance
                .SendEachForMulticastAsync(message, cancellationToken);

            _logger.LogInformation(
                "FCM multicast sent. Success: {SuccessCount}, Failure: {FailureCount}",
                response.SuccessCount,
                response.FailureCount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send FCM push notification.");
        }
    }
}
