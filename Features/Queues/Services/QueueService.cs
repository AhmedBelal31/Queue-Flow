using Microsoft.EntityFrameworkCore;
using QueueFlow.Common.Exceptions;
using QueueFlow.Data;
using QueueFlow.Features.Notifications.Services;
using QueueFlow.Features.Queues.DTOs;
using QueueFlow.Features.Queues.Entities;
using QueueFlow.Features.Queues.Enums;
using QueueFlow.Features.Tickets.Enums;

namespace QueueFlow.Features.Queues.Services;

public class QueueService(
    QueueFlowDbContext context,
    INotificationService notificationService,
    ILogger<QueueService> logger) : IQueueService
{
    public async Task<QueueResponse> CreateAsync(
        Guid providerId,
        CreateQueueRequest request,
        CancellationToken cancellationToken = default)
    {
        var service = await context.Services
            .AsNoTracking()
            .FirstOrDefaultAsync(
                s => s.Id == request.ServiceId && s.ProviderId == providerId && s.IsActive,
                cancellationToken);

        if (service is null)
        {
            throw new NotFoundException($"Active service with ID '{request.ServiceId}' was not found for this provider.");
        }

        // 1. Check ProviderHolidays first (exceptions override weekly schedule)
        var isHoliday = await context.ProviderHolidays
            .AnyAsync(h => h.ProviderId == providerId && h.Date == request.QueueDate, cancellationToken);

        if (isHoliday)
        {
            throw new BadRequestException("Cannot create a queue on a scheduled holiday date.");
        }

        // 2. Check WorkingHours second
        var workingHour = await context.WorkingHours
            .AsNoTracking()
            .FirstOrDefaultAsync(
                w => w.ProviderId == providerId && w.DayOfWeek == request.QueueDate.DayOfWeek,
                cancellationToken);

        if (workingHour is { IsClosed: true })
        {
            throw new BadRequestException($"Cannot create a queue on {request.QueueDate.DayOfWeek} because the provider is closed.");
        }

        var exists = await context.Queues
            .AnyAsync(
                q => q.ProviderId == providerId &&
                     q.ServiceId == request.ServiceId &&
                     q.QueueDate == request.QueueDate,
                cancellationToken);

        if (exists)
        {
            throw new ConflictException("A queue for this service on this date already exists.");
        }

        var queue = new Queue
        {
            ProviderId = providerId,
            ServiceId = request.ServiceId,
            Name = request.Name.Trim(),
            QueueDate = request.QueueDate,
            Status = QueueStatus.Open,
            MaxCapacity = request.MaxCapacity,
            CurrentTicketNumber = 0,
            CreatedAt = DateTime.UtcNow
        };

        context.Queues.Add(queue);
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Queue created. QueueId: {QueueId}, ProviderId: {ProviderId}, Date: {QueueDate}",
            queue.Id,
            providerId,
            queue.QueueDate);

        return MapToResponse(queue, service.Name);
    }

    public async Task<List<QueueResponse>> GetByProviderAsync(
        Guid providerId,
        DateOnly? date = null,
        CancellationToken cancellationToken = default)
    {
        var query = context.Queues
            .AsNoTracking()
            .Where(q => q.ProviderId == providerId);

        if (date.HasValue)
        {
            query = query.Where(q => q.QueueDate == date.Value);
        }

        return await query
            .OrderByDescending(q => q.QueueDate)
            .ThenBy(q => q.Name)
            .Select(q => new QueueResponse
            {
                Id = q.Id,
                ProviderId = q.ProviderId,
                ServiceId = q.ServiceId,
                ServiceName = q.Service.Name,
                Name = q.Name,
                QueueDate = q.QueueDate,
                Status = q.Status.ToString(),
                MaxCapacity = q.MaxCapacity,
                CurrentTicketNumber = q.CurrentTicketNumber,
                WaitingCount = q.Tickets.Count(t => t.Status == TicketStatus.Waiting),
                CreatedAt = q.CreatedAt
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<QueueResponse> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var queue = await context.Queues
            .AsNoTracking()
            .Include(q => q.Service)
            .FirstOrDefaultAsync(q => q.Id == id, cancellationToken);

        if (queue is null)
        {
            throw new NotFoundException($"Queue with ID '{id}' was not found.");
        }

        return MapToResponse(queue, queue.Service.Name);
    }

    public async Task<QueueResponse> UpdateStatusAsync(
        Guid providerId,
        Guid queueId,
        QueueStatus status,
        CancellationToken cancellationToken = default)
    {
        var queue = await context.Queues
            .Include(q => q.Service)
            .FirstOrDefaultAsync(
                q => q.Id == queueId && q.ProviderId == providerId,
                cancellationToken);

        if (queue is null)
        {
            throw new NotFoundException($"Queue with ID '{queueId}' was not found.");
        }

        queue.Status = status;
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Queue status updated. QueueId: {QueueId}, Status: {Status}",
            queue.Id,
            status);

        var response = MapToResponse(queue, queue.Service.Name);

        await notificationService.NotifyQueueGroupAsync(
            queue.Id,
            "QueueStatusChanged",
            response,
            cancellationToken);

        return response;
    }

    public async Task DeleteAsync(
        Guid providerId,
        Guid queueId,
        CancellationToken cancellationToken = default)
    {
        var queue = await context.Queues
            .FirstOrDefaultAsync(
                q => q.Id == queueId && q.ProviderId == providerId,
                cancellationToken);

        if (queue is null)
        {
            throw new NotFoundException($"Queue with ID '{queueId}' was not found.");
        }

        context.Queues.Remove(queue);
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Queue deleted. QueueId: {QueueId}, ProviderId: {ProviderId}", queueId, providerId);
    }

    private static QueueResponse MapToResponse(Queue queue, string serviceName)
    {
        return new QueueResponse
        {
            Id = queue.Id,
            ProviderId = queue.ProviderId,
            ServiceId = queue.ServiceId,
            ServiceName = serviceName,
            Name = queue.Name,
            QueueDate = queue.QueueDate,
            Status = queue.Status.ToString(),
            MaxCapacity = queue.MaxCapacity,
            CurrentTicketNumber = queue.CurrentTicketNumber,
            CreatedAt = queue.CreatedAt
        };
    }
}
