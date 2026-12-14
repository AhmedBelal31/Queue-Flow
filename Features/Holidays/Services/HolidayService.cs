using Microsoft.EntityFrameworkCore;
using QueueFlow.Common.Exceptions;
using QueueFlow.Data;
using QueueFlow.Features.Holidays.DTOs;
using QueueFlow.Features.Holidays.Entities;

namespace QueueFlow.Features.Holidays.Services;

public class HolidayService(
    QueueFlowDbContext context,
    ILogger<HolidayService> logger) : IHolidayService
{
    public async Task<HolidayResponse> CreateAsync(
        Guid providerId,
        CreateHolidayRequest request,
        CancellationToken cancellationToken = default)
    {
        var exists = await context.ProviderHolidays
            .AnyAsync(h => h.ProviderId == providerId && h.Date == request.Date, cancellationToken);

        if (exists)
        {
            throw new ConflictException("A holiday for this date already exists for this provider.");
        }

        var holiday = new ProviderHoliday
        {
            ProviderId = providerId,
            Date = request.Date,
            Reason = request.Reason.Trim()
        };

        context.ProviderHolidays.Add(holiday);
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Holiday added. HolidayId: {HolidayId}, ProviderId: {ProviderId}, Date: {Date}",
            holiday.Id,
            providerId,
            holiday.Date);

        return new HolidayResponse
        {
            Id = holiday.Id,
            ProviderId = holiday.ProviderId,
            Date = holiday.Date,
            Reason = holiday.Reason
        };
    }

    public async Task<List<HolidayResponse>> GetByProviderAsync(
        Guid providerId,
        CancellationToken cancellationToken = default)
    {
        return await context.ProviderHolidays
            .AsNoTracking()
            .Where(h => h.ProviderId == providerId)
            .OrderBy(h => h.Date)
            .Select(h => new HolidayResponse
            {
                Id = h.Id,
                ProviderId = h.ProviderId,
                Date = h.Date,
                Reason = h.Reason
            })
            .ToListAsync(cancellationToken);
    }

    public async Task DeleteAsync(
        Guid providerId,
        Guid holidayId,
        CancellationToken cancellationToken = default)
    {
        var holiday = await context.ProviderHolidays
            .FirstOrDefaultAsync(
                h => h.Id == holidayId && h.ProviderId == providerId,
                cancellationToken);

        if (holiday is null)
        {
            throw new NotFoundException($"Holiday with ID '{holidayId}' was not found.");
        }

        context.ProviderHolidays.Remove(holiday);
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Holiday deleted. HolidayId: {HolidayId}, ProviderId: {ProviderId}",
            holidayId,
            providerId);
    }
}
