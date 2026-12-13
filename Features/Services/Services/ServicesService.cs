using Microsoft.EntityFrameworkCore;
using QueueFlow.Common.Exceptions;
using QueueFlow.Data;
using QueueFlow.Features.Services.DTOs;
using QueueFlow.Features.Services.Entities;

namespace QueueFlow.Features.Services.Services;

public class ServicesService(
    QueueFlowDbContext context,
    ILogger<ServicesService> logger) : IServicesService
{
    public async Task<ServiceResponse> CreateAsync(
        Guid providerId,
        CreateServiceRequest request,
        CancellationToken cancellationToken = default)
    {
        var service = new Service
        {
            ProviderId = providerId,
            Name = request.Name.Trim(),
            Description = request.Description.Trim(),
            Price = request.Price,
            DurationInMinutes = request.DurationInMinutes,
            IsActive = true
        };

        context.Services.Add(service);
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Service created. ServiceId: {ServiceId}, ProviderId: {ProviderId}",
            service.Id,
            providerId);

        return MapToResponse(service);
    }

    public async Task<List<ServiceResponse>> GetByProviderAsync(
        Guid providerId,
        bool onlyActive = true,
        CancellationToken cancellationToken = default)
    {
        var query = context.Services
            .AsNoTracking()
            .Where(s => s.ProviderId == providerId);

        if (onlyActive)
        {
            query = query.Where(s => s.IsActive);
        }

        return await query
            .OrderBy(s => s.Name)
            .Select(s => new ServiceResponse
            {
                Id = s.Id,
                ProviderId = s.ProviderId,
                Name = s.Name,
                Description = s.Description,
                Price = s.Price,
                DurationInMinutes = s.DurationInMinutes,
                IsActive = s.IsActive
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<ServiceResponse> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var service = await context.Services
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

        if (service is null)
        {
            throw new NotFoundException($"Service with ID '{id}' was not found.");
        }

        return MapToResponse(service);
    }

    public async Task<ServiceResponse> UpdateAsync(
        Guid providerId,
        Guid serviceId,
        UpdateServiceRequest request,
        CancellationToken cancellationToken = default)
    {
        var service = await context.Services
            .FirstOrDefaultAsync(
                s => s.Id == serviceId && s.ProviderId == providerId,
                cancellationToken);

        if (service is null)
        {
            throw new NotFoundException($"Service with ID '{serviceId}' was not found.");
        }

        service.Name = request.Name.Trim();
        service.Description = request.Description.Trim();
        service.Price = request.Price;
        service.DurationInMinutes = request.DurationInMinutes;
        service.IsActive = request.IsActive;

        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Service updated. ServiceId: {ServiceId}, ProviderId: {ProviderId}",
            service.Id,
            providerId);

        return MapToResponse(service);
    }

    public async Task DeleteAsync(
        Guid providerId,
        Guid serviceId,
        CancellationToken cancellationToken = default)
    {
        var service = await context.Services
            .FirstOrDefaultAsync(
                s => s.Id == serviceId && s.ProviderId == providerId,
                cancellationToken);

        if (service is null)
        {
            throw new NotFoundException($"Service with ID '{serviceId}' was not found.");
        }

        context.Services.Remove(service);
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Service deleted. ServiceId: {ServiceId}, ProviderId: {ProviderId}",
            serviceId,
            providerId);
    }

    private static ServiceResponse MapToResponse(Service service)
    {
        return new ServiceResponse
        {
            Id = service.Id,
            ProviderId = service.ProviderId,
            Name = service.Name,
            Description = service.Description,
            Price = service.Price,
            DurationInMinutes = service.DurationInMinutes,
            IsActive = service.IsActive
        };
    }
}
