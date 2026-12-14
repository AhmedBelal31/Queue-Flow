using QueueFlow.Features.Holidays.DTOs;

namespace QueueFlow.Features.Holidays.Services;

public interface IHolidayService
{
    Task<HolidayResponse> CreateAsync(
        Guid providerId,
        CreateHolidayRequest request,
        CancellationToken cancellationToken = default);

    Task<List<HolidayResponse>> GetByProviderAsync(
        Guid providerId,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        Guid providerId,
        Guid holidayId,
        CancellationToken cancellationToken = default);
}
