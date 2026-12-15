using Microsoft.EntityFrameworkCore;
using QueueFlow.Data;
using QueueFlow.Features.Appointments.Enums;
using QueueFlow.Features.Dashboard.DTOs;
using QueueFlow.Features.Tickets.Enums;

namespace QueueFlow.Features.Dashboard.Services;

public class DashboardService(QueueFlowDbContext context) : IDashboardService
{
    public async Task<DashboardSummaryResponse> GetProviderSummaryAsync(
        Guid providerId,
        DateOnly? fromDate = null,
        DateOnly? toDate = null,
        CancellationToken cancellationToken = default)
    {
        var effectiveTo = toDate ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var effectiveFrom = fromDate ?? effectiveTo.AddDays(-30);

        var startUtc = effectiveFrom.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var endUtcExclusive = effectiveTo.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

        // 1. Ticket stats
        var tickets = await context.QueueTickets
            .AsNoTracking()
            .Where(t => t.Queue.ProviderId == providerId &&
                        t.CreatedAt >= startUtc &&
                        t.CreatedAt < endUtcExclusive)
            .Select(t => new
            {
                t.Status,
                t.ServedByEmployeeId,
                ServiceId = t.Queue.ServiceId,
                ServiceName = t.Queue.Service.Name,
                ServicePrice = t.Queue.Service.Price
            })
            .ToListAsync(cancellationToken);

        var totalTickets = tickets.Count;
        var noShowTickets = tickets.Count(t => t.Status == TicketStatus.NoShow);

        var ticketStats = new TicketStatsResponse
        {
            Total = totalTickets,
            Waiting = tickets.Count(t => t.Status == TicketStatus.Waiting),
            Called = tickets.Count(t => t.Status == TicketStatus.Called),
            InProgress = tickets.Count(t => t.Status == TicketStatus.InProgress),
            Completed = tickets.Count(t => t.Status == TicketStatus.Completed),
            Cancelled = tickets.Count(t => t.Status == TicketStatus.Cancelled),
            NoShow = noShowTickets,
            Expired = tickets.Count(t => t.Status == TicketStatus.Expired),
            NoShowRatePercent = totalTickets > 0
                ? Math.Round((double)noShowTickets / totalTickets * 100, 2)
                : 0
        };

        // 2. Appointment stats
        var appointments = await context.Appointments
            .AsNoTracking()
            .Where(a => a.Service.ProviderId == providerId &&
                        a.AppointmentDate >= startUtc &&
                        a.AppointmentDate < endUtcExclusive)
            .Select(a => new
            {
                a.Status,
                a.ServedByEmployeeId,
                a.ServiceId,
                ServiceName = a.Service.Name,
                a.PriceAtBooking
            })
            .ToListAsync(cancellationToken);

        var appointmentStats = new AppointmentStatsResponse
        {
            Total = appointments.Count,
            Pending = appointments.Count(a => a.Status == AppointmentStatus.Pending),
            Confirmed = appointments.Count(a => a.Status == AppointmentStatus.Confirmed),
            InProgress = appointments.Count(a => a.Status == AppointmentStatus.InProgress),
            Completed = appointments.Count(a => a.Status == AppointmentStatus.Completed),
            Cancelled = appointments.Count(a => a.Status == AppointmentStatus.Cancelled),
            NoShow = appointments.Count(a => a.Status == AppointmentStatus.NoShow),
            TotalRevenue = appointments
                .Where(a => a.Status == AppointmentStatus.Completed)
                .Sum(a => a.PriceAtBooking)
        };

        // 3. Employee performance
        var employees = await context.Employees
            .AsNoTracking()
            .Where(e => e.ProviderId == providerId)
            .Select(e => new { e.Id, e.FullName })
            .ToListAsync(cancellationToken);

        var employeePerformance = employees
            .Select(e =>
            {
                var empTickets = tickets
                    .Where(t => t.ServedByEmployeeId == e.Id && t.Status == TicketStatus.Completed)
                    .ToList();

                var empAppointments = appointments
                    .Where(a => a.ServedByEmployeeId == e.Id && a.Status == AppointmentStatus.Completed)
                    .ToList();

                return new EmployeePerformanceResponse
                {
                    EmployeeId = e.Id,
                    FullName = e.FullName,
                    TicketsCompleted = empTickets.Count,
                    AppointmentsCompleted = empAppointments.Count,
                    RevenueGenerated = empTickets.Sum(t => t.ServicePrice) + empAppointments.Sum(a => a.PriceAtBooking)
                };
            })
            .OrderByDescending(e => e.TicketsCompleted + e.AppointmentsCompleted)
            .ToList();

        // 4. Top services
        var services = await context.Services
            .AsNoTracking()
            .Where(s => s.ProviderId == providerId)
            .Select(s => new { s.Id, s.Name })
            .ToListAsync(cancellationToken);

        var topServices = services
            .Select(s =>
            {
                var svcTickets = tickets.Where(t => t.ServiceId == s.Id).ToList();
                var svcAppointments = appointments.Where(a => a.ServiceId == s.Id).ToList();

                var revenue = svcTickets
                    .Where(t => t.Status == TicketStatus.Completed)
                    .Sum(t => t.ServicePrice)
                    + svcAppointments
                    .Where(a => a.Status == AppointmentStatus.Completed)
                    .Sum(a => a.PriceAtBooking);

                return new TopServiceResponse
                {
                    ServiceId = s.Id,
                    ServiceName = s.Name,
                    TotalTickets = svcTickets.Count,
                    TotalAppointments = svcAppointments.Count,
                    RevenueGenerated = revenue
                };
            })
            .OrderByDescending(s => s.TotalTickets + s.TotalAppointments)
            .ToList();

        return new DashboardSummaryResponse
        {
            FromDate = effectiveFrom,
            ToDate = effectiveTo,
            Tickets = ticketStats,
            Appointments = appointmentStats,
            EmployeePerformance = employeePerformance,
            TopServices = topServices
        };
    }
}
