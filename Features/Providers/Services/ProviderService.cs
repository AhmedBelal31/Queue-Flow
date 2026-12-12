using QueueFlow.Features.Providers.Data.Entity;
using QueueFlow.Features.Providers.Extensions;
using QueueFlow.Data;
using Microsoft.EntityFrameworkCore;
using QueueFlow.Features.Providers.DTOs;
using QueueFlow.Features.Providers.Mappings;

namespace QueueFlow.Features.Providers.Services;





public class ProviderService(
    QueueFlowDbContext context,
    ILogger<ProviderService> logger) : IProviderService
{
    public async Task<ProviderResponse> CreateAsync(
        CreateProviderRequest request,
        CancellationToken cancellationToken = default)
    {
        var provider = new Provider
        {
            Name = request.Name,
            Description = request.Description,
            PhoneNumber = request.PhoneNumber,
            Address = request.Address,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await context.Providers.AddAsync(provider, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Provider created successfully. ProviderId: {ProviderId}",
            provider.Id);

        return provider.ToResponse();
    }

    public async Task<PagedResponse<ProviderResponse>> GetAllAsync(
        ProviderQueryParameters parameters,
        CancellationToken cancellationToken = default)
    {
        var pageNumber = Math.Max(1, parameters.PageNumber);
        var pageSize = Math.Clamp(parameters.PageSize, 1, 100);

        IQueryable<Provider> query = context.Providers
            .AsNoTracking()
            .ApplyFilters(parameters)
            .ApplySearch(parameters.Search);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .ApplySorting(parameters.SortBy, parameters.SortDescending)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new ProviderResponse
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                PhoneNumber = p.PhoneNumber,
                Address = p.Address,
                CreatedAt = p.CreatedAt
            })
            .ToListAsync(cancellationToken);

        logger.LogDebug(
            "Retrieved providers. Page: {PageNumber}, PageSize: {PageSize}, TotalCount: {TotalCount}",
            pageNumber,
            pageSize,
            totalCount);

        return new PagedResponse<ProviderResponse>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(
                (double)totalCount / pageSize)
        };
    }

    public async Task<ProviderResponse?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var provider = await context.Providers
            .AsNoTracking()
            .FirstOrDefaultAsync(
                p => p.Id == id,
                cancellationToken);

        if (provider is null)
        {
            logger.LogDebug(
                "Provider not found. ProviderId: {ProviderId}",
                id);

            return null;
        }

        return provider.ToResponse();
    }

    public async Task<ProviderResponse?> UpdateAsync(
        Guid id,
        UpdateProviderRequest request,
        CancellationToken cancellationToken = default)
    {
        var provider = await context.Providers
            .FirstOrDefaultAsync(
                p => p.Id == id,
                cancellationToken);

        if (provider is null)
        {
            logger.LogDebug(
                "Cannot update provider because it was not found. ProviderId: {ProviderId}",
                id);

            return null;
        }

        provider.Name = request.Name;
        provider.Description = request.Description;
        provider.PhoneNumber = request.PhoneNumber;
        provider.Address = request.Address;

        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Provider updated successfully. ProviderId: {ProviderId}",
            provider.Id);

        return provider.ToResponse();
    }

    public async Task<bool> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var provider = await context.Providers
            .FirstOrDefaultAsync(
                p => p.Id == id,
                cancellationToken);

        if (provider is null)
        {
            logger.LogDebug(
                "Cannot delete provider because it was not found. ProviderId: {ProviderId}",
                id);

            return false;
        }

        context.Providers.Remove(provider);

        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Provider deleted successfully. ProviderId: {ProviderId}",
            id);

        return true;
    }
}
