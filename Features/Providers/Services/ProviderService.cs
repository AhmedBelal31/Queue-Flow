using Microsoft.EntityFrameworkCore;

namespace QueueFlow.Features.Providers.Services;

using QueueFlow.Data;
using QueueFlow.Features.Providers.DTOs;
using QueueFlow.Features.Providers.Mappings;

public class ProviderService(QueueFlowDbContext context) : IProviderService
{
    public async Task<List<ProviderResponse>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var providers = await context.Providers
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return providers
            .Select(provider => provider.ToResponse())
            .ToList();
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