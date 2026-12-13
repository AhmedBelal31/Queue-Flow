using Microsoft.EntityFrameworkCore;
using QueueFlow.Common.Exceptions;
using QueueFlow.Common.Responses;
using QueueFlow.Data;
using QueueFlow.Features.Providers.DTOs;
using QueueFlow.Features.Providers.Entities;
using QueueFlow.Features.Providers.Extensions;
using QueueFlow.Features.Providers.Mappings;


namespace QueueFlow.Features.Providers.Services;



public class ProviderService(
    QueueFlowDbContext context,
    ILogger<ProviderService> logger) : IProviderService
{
    public async Task<ProviderResponse> CreateAsync(
        Guid userId,
        CreateProviderRequest request,
        CancellationToken cancellationToken = default)
    {
        await EnsurePhoneNumberIsAvailableAsync(
            request.PhoneNumber,
            null,
            cancellationToken);

        var provider = new Provider
        {
            UserId = userId,
            Name = request.Name,
            Description = request.Description,
            PhoneNumber = request.PhoneNumber,
            Address = request.Address,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        context.Providers.Add(provider);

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

    public async Task<ProviderResponse> GetByIdAsync(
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
            throw new NotFoundException(
                $"Provider with ID '{id}' was not found.");
        }

        return provider.ToResponse();
    }

    public async Task<ProviderResponse> UpdateAsync(
        Guid id,
        UpdateProviderRequest request,
        CancellationToken cancellationToken = default)
    {
        var provider = await GetProviderOrThrowAsync(
            id,
            cancellationToken);

        await EnsurePhoneNumberIsAvailableAsync(
            request.PhoneNumber,
            id,
            cancellationToken);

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

    public async Task DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var provider = await GetProviderOrThrowAsync(
            id,
            cancellationToken);

        context.Providers.Remove(provider);

        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Provider deleted successfully. ProviderId: {ProviderId}",
            id);
    }

    private async Task<Provider> GetProviderOrThrowAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var provider = await context.Providers
            .FirstOrDefaultAsync(
                p => p.Id == id,
                cancellationToken);

        return provider ?? throw new NotFoundException(
            $"Provider with ID '{id}' was not found.");
    }

    private async Task EnsurePhoneNumberIsAvailableAsync(
        string phoneNumber,
        Guid? excludedProviderId,
        CancellationToken cancellationToken)
    {
        var phoneNumberExists = await context.Providers
            .AnyAsync(
                x => x.PhoneNumber == phoneNumber
                     && (excludedProviderId == null ||
                         x.Id != excludedProviderId),
                cancellationToken);

        if (phoneNumberExists)
        {
            throw new ConflictException(
                "A provider with this phone number already exists.");
        }
    }
}