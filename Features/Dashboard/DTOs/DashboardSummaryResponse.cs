namespace QueueFlow.Features.Dashboard.DTOs;

public class DashboardSummaryResponse
{
    public DateOnly FromDate { get; set; }

    public DateOnly ToDate { get; set; }

    public TicketStatsResponse Tickets { get; set; } = new();

    public AppointmentStatsResponse Appointments { get; set; } = new();

    public List<EmployeePerformanceResponse> EmployeePerformance { get; set; } = [];

    public List<TopServiceResponse> TopServices { get; set; } = [];
}

public class TicketStatsResponse
{
    public int Total { get; set; }

    public int Waiting { get; set; }

    public int Called { get; set; }

    public int InProgress { get; set; }

    public int Completed { get; set; }

    public int Cancelled { get; set; }

    public int NoShow { get; set; }

    public int Expired { get; set; }

    public double NoShowRatePercent { get; set; }
}

public class AppointmentStatsResponse
{
    public int Total { get; set; }

    public int Pending { get; set; }

    public int Confirmed { get; set; }

    public int InProgress { get; set; }

    public int Completed { get; set; }

    public int Cancelled { get; set; }

    public int NoShow { get; set; }

    public decimal TotalRevenue { get; set; }
}

public class EmployeePerformanceResponse
{
    public Guid EmployeeId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public int TicketsCompleted { get; set; }

    public int AppointmentsCompleted { get; set; }

    public decimal RevenueGenerated { get; set; }
}

public class TopServiceResponse
{
    public Guid ServiceId { get; set; }

    public string ServiceName { get; set; } = string.Empty;

    public int TotalTickets { get; set; }

    public int TotalAppointments { get; set; }

    public decimal RevenueGenerated { get; set; }
}
