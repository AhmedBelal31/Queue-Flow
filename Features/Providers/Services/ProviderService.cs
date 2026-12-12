using Microsoft.EntityFrameworkCore;
using QueueFlow.Features.Providers.Data.Entity;
using QueueFlow.Features.Providers.Extensions;

namespace QueueFlow.Features.Providers.Services;

using QueueFlow.Data;
using QueueFlow.Features.Providers.DTOs;
using QueueFlow.Features.Providers.Mappings;


using Microsoft.EntityFrameworkCore;
using QueueFlow.Data;
using QueueFlow.Features.Providers;
using QueueFlow.Features.Providers.DTOs;
using QueueFlow.Features.Providers.Mappings;



public class ProviderService(QueueFlowDbContext context) : IProviderService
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

        await context.Providers.AddAsync(
            provider,
            cancellationToken);

        await context.SaveChangesAsync(cancellationToken);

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

        var providers = await query
            .ApplySorting(parameters.SortBy, parameters.SortDescending)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var items = providers
            .Select(p => p.ToResponse())
            .ToList();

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

        return provider?.ToResponse();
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
            return null;

        provider.Name = request.Name;
        provider.Description = request.Description;
        provider.PhoneNumber = request.PhoneNumber;
        provider.Address = request.Address;

        await context.SaveChangesAsync(cancellationToken);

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
            return false;

        context.Providers.Remove(provider);

        await context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
