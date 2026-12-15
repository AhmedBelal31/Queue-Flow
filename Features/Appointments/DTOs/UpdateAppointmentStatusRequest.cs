using QueueFlow.Features.Appointments.Enums;

namespace QueueFlow.Features.Appointments.DTOs;

public class UpdateAppointmentStatusRequest
{
    public AppointmentStatus Status { get; set; }
}
