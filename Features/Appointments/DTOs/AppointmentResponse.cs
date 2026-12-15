namespace QueueFlow.Features.Appointments.DTOs;

public class AppointmentResponse
{
    public Guid Id { get; set; }

    public Guid CustomerId { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public Guid ServiceId { get; set; }

    public string ServiceName { get; set; } = string.Empty;

    public Guid ProviderId { get; set; }

    public Guid? ServedByEmployeeId { get; set; }

    public string? EmployeeName { get; set; }

    public DateTime AppointmentDate { get; set; }

    public DateTime EndDate { get; set; }

    public decimal PriceAtBooking { get; set; }

    public string Status { get; set; } = string.Empty;

    public DateTime? HoldExpiresAt { get; set; }

    public DateTime CreatedAt { get; set; }
}
