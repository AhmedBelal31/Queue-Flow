using Microsoft.EntityFrameworkCore;
using QueueFlow.Data;
using QueueFlow.Features.Queues.Enums;
using QueueFlow.Features.Tickets.Enums;

namespace QueueFlow.Features.Tickets.Services;

public class TicketExpirationService(
    IServiceScopeFactory scopeFactory,
    ILogger<TicketExpirationService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(1));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                await ExpirePastQueuesAndTicketsAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error while expiring past queues and tickets.");
            }
        }
    }

    private async Task ExpirePastQueuesAndTicketsAsync(CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<QueueFlowDbContext>();

        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var pastQueues = await context.Queues
            .Where(q => q.QueueDate < today && q.Status != QueueStatus.Closed)
            .ToListAsync(cancellationToken);

        foreach (var queue in pastQueues)
        {
            queue.Status = QueueStatus.Closed;
        }

        var expiredTickets = await context.QueueTickets
            .Where(t => t.Status == TicketStatus.Waiting && t.Queue.QueueDate < today)
            .ToListAsync(cancellationToken);

        foreach (var ticket in expiredTickets)
        {
            ticket.Status = TicketStatus.Expired;
            ticket.CompletedAt = DateTime.UtcNow;
        }

        var now = DateTime.UtcNow;
        var calledTickets = await context.QueueTickets
            .Include(t => t.Queue)
                .ThenInclude(q => q.Provider)
            .Where(t => t.Status == TicketStatus.Called && t.CalledAt != null)
            .ToListAsync(cancellationToken);

        var timedOutCount = 0;
        foreach (var ticket in calledTickets)
        {
            var timeoutMinutes = ticket.Queue.Provider.NoShowTimeoutMinutes;
            if (now >= ticket.CalledAt!.Value.AddMinutes(timeoutMinutes))
            {
                ticket.Status = TicketStatus.NoShow;
                ticket.CompletedAt = now;
                timedOutCount++;
            }
        }

        if (pastQueues.Count > 0 || expiredTickets.Count > 0 || timedOutCount > 0)
        {
            await context.SaveChangesAsync(cancellationToken);
            logger.LogInformation(
                "Closed {QueueCount} past queues, expired {TicketCount} waiting tickets, and auto-marked {NoShowCount} called tickets as NoShow.",
                pastQueues.Count,
                expiredTickets.Count,
                timedOutCount);
        }
    }
}
