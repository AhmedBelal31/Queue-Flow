using QueueFlow.Features.Providers.Data.Entity;
using QueueFlow.Features.Providers.DTOs;

namespace QueueFlow.Features.Providers.Extensions;

public static class ProviderQueryExtensions
{
    public static IQueryable<Provider> ApplyFilters(
        this IQueryable<Provider> query,
        ProviderQueryParameters parameters)
    {
        if (parameters.IsActive.HasValue)
        {
            query = query.Where(p =>
                p.IsActive == parameters.IsActive.Value);
        }

        return query;
    }

    public static IQueryable<Provider> ApplySearch(
        this IQueryable<Provider> query,
        string? search)
    {
        if (string.IsNullOrWhiteSpace(search))
            return query;

        search = search.Trim();

        return query.Where(p =>
            p.Name.Contains(search) ||
            p.Description.Contains(search) ||
            p.PhoneNumber.Contains(search) ||
            p.Address.Contains(search));
    }

    public static IOrderedQueryable<Provider> ApplySorting(
        this IQueryable<Provider> query,
        string? sortBy,
        bool sortDescending)
    {
        sortBy = string.IsNullOrWhiteSpace(sortBy)
            ? "createdat"
            : sortBy.Trim().ToLowerInvariant();

        IOrderedQueryable<Provider> orderedQuery = sortBy switch
        {
            "name" => sortDescending
                ? query.OrderByDescending(p => p.Name)
                : query.OrderBy(p => p.Name),

            "address" => sortDescending
                ? query.OrderByDescending(p => p.Address)
                : query.OrderBy(p => p.Address),

            "createdat" => sortDescending
                ? query.OrderByDescending(p => p.CreatedAt)
                : query.OrderBy(p => p.CreatedAt),

            _ => query.OrderByDescending(p => p.CreatedAt)
        };

        return orderedQuery.ThenBy(p => p.Id);
    }
}