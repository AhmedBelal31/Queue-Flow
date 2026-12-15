using QueueFlow.Features.Appointments.DTOs;
using QueueFlow.Features.Appointments.Enums;

namespace QueueFlow.Features.Appointments.Services;

public interface IAppointmentService
{
    Task<List<AvailableSlotResponse>> GetAvailableSlotsAsync(
        Guid serviceId,
        Guid employeeId,
        DateOnly date,
        CancellationToken cancellationToken = default);

    Task<AppointmentResponse> BookAsync(
        Guid customerId,
        CreateAppointmentRequest request,
        CancellationToken cancellationToken = default);

    Task<AppointmentResponse> ConfirmAsync(
        Guid customerId,
        Guid appointmentId,
        CancellationToken cancellationToken = default);

    Task<AppointmentResponse> CancelAsync(
        Guid customerId,
        Guid appointmentId,
        CancellationToken cancellationToken = default);

    Task<List<AppointmentResponse>> GetMyAppointmentsAsync(
        Guid customerId,
        CancellationToken cancellationToken = default);

    Task<List<AppointmentResponse>> GetProviderAppointmentsAsync(
        Guid providerId,
        DateOnly? date = null,
        AppointmentStatus? status = null,
        CancellationToken cancellationToken = default);

    Task<AppointmentResponse> UpdateStatusAsync(
        Guid providerId,
        Guid appointmentId,
        AppointmentStatus status,
        CancellationToken cancellationToken = default);
}
