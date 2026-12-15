using Microsoft.EntityFrameworkCore;
using QueueFlow.Data;
using QueueFlow.Features.Appointments.Enums;

namespace QueueFlow.Features.Appointments.Services;

public class AppointmentHoldExpirationService(
    IServiceScopeFactory scopeFactory,
    ILogger<AppointmentHoldExpirationService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(30));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                await ReleaseExpiredHoldsAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error while releasing expired appointment holds.");
            }
        }
    }

    private async Task ReleaseExpiredHoldsAsync(CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<QueueFlowDbContext>();

        var now = DateTime.UtcNow;

        var expiredHolds = await context.Appointments
            .Where(a => a.Status == AppointmentStatus.Pending &&
                        a.HoldExpiresAt != null &&
                        a.HoldExpiresAt <= now)
            .ToListAsync(cancellationToken);

        if (expiredHolds.Count == 0)
        {
            return;
        }

        foreach (var appointment in expiredHolds)
        {
            appointment.Status = AppointmentStatus.Cancelled;
            appointment.HoldExpiresAt = null;
        }

        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Released {Count} expired appointment holds.", expiredHolds.Count);
    }
}
