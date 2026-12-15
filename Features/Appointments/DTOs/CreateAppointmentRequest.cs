namespace QueueFlow.Features.Appointments.DTOs;

public class CreateAppointmentRequest
{
    public Guid ServiceId { get; set; }

    public Guid EmployeeId { get; set; }

    public DateTime AppointmentDate { get; set; }
}
