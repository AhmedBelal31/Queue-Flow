
using QueueFlow.Features.Providers.Data.Entity;
using QueueFlow.Features.Providers.DTOs;

namespace QueueFlow.Features.Providers.Mappings;

public static class ProviderMappingExtensions
{
    public static ProviderResponse ToResponse(this Provider provider)
    {
        return new ProviderResponse
        {
            Id = provider.Id,
            Name = provider.Name,
            Description = provider.Description,
            PhoneNumber = provider.PhoneNumber,
            Address = provider.Address,
            CreatedAt = provider.CreatedAt
        };
    }
}
