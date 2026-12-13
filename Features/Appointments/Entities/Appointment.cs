using QueueFlow.Features.Appointments.Enums;
using QueueFlow.Features.Customers.Entities;
using QueueFlow.Features.Employees.Entities;
using QueueFlow.Features.Services.Entities;

namespace QueueFlow.Features.Appointments.Entities;

public class Appointment
{
    public Guid Id { get; set; }

    public Guid CustomerId { get; set; }

    public Guid ServiceId { get; set; }

    public Guid? ServedByEmployeeId { get; set; }

    public DateTime AppointmentDate { get; set; }

    public int TicketNumber { get; set; }

    public decimal PriceAtBooking { get; set; }

    public AppointmentStatus Status { get; set; }
        = AppointmentStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    public Customer Customer { get; set; } = null!;

    public Service Service { get; set; } = null!;

    public Employee? ServedByEmployee { get; set; }


}