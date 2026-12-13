namespace QueueFlow.Features.Providers.DTOs;


public class ProviderQueryParameters
{
    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 10;

    public string? Search { get; set; }

    public bool? IsActive { get; set; }

    public string SortBy { get; set; } = "createdAt";

    public bool SortDescending { get; set; } = true;
}
