using Microsoft.EntityFrameworkCore;
using QueueFlow.Common.Exceptions;
using QueueFlow.Data;
using QueueFlow.Features.Appointments.DTOs;
using QueueFlow.Features.Appointments.Entities;
using QueueFlow.Features.Appointments.Enums;

namespace QueueFlow.Features.Appointments.Services;

public class AppointmentService(
    QueueFlowDbContext context,
    ILogger<AppointmentService> logger) : IAppointmentService
{
    private const int HoldDurationMinutes = 3;

    public async Task<List<AvailableSlotResponse>> GetAvailableSlotsAsync(
        Guid serviceId,
        Guid employeeId,
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        var service = await context.Services
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == serviceId && s.IsActive, cancellationToken);

        if (service is null)
        {
            throw new NotFoundException($"Active service with ID '{serviceId}' was not found.");
        }

        var employeeExists = await context.Employees
            .AnyAsync(e => e.Id == employeeId && e.ProviderId == service.ProviderId && e.IsActive, cancellationToken);

        if (!employeeExists)
        {
            throw new NotFoundException($"Active employee with ID '{employeeId}' was not found for this provider.");
        }

        var isHoliday = await context.ProviderHolidays
            .AnyAsync(h => h.ProviderId == service.ProviderId && h.Date == date, cancellationToken);

        if (isHoliday)
        {
            return [];
        }

        var workingHour = await context.WorkingHours
            .AsNoTracking()
            .FirstOrDefaultAsync(
                w => w.ProviderId == service.ProviderId && w.DayOfWeek == date.DayOfWeek,
                cancellationToken);

        if (workingHour is null || workingHour.IsClosed)
        {
            return [];
        }

        var dayStart = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var dayEnd = dayStart.AddDays(1);
        var now = DateTime.UtcNow;

        var bookedRanges = await context.Appointments
            .AsNoTracking()
            .Where(a => a.ServedByEmployeeId == employeeId &&
                        a.AppointmentDate >= dayStart &&
                        a.AppointmentDate < dayEnd &&
                        (a.Status == AppointmentStatus.Confirmed ||
                         a.Status == AppointmentStatus.InProgress ||
                         (a.Status == AppointmentStatus.Pending &&
                          (a.HoldExpiresAt == null || a.HoldExpiresAt > now))))
            .Select(a => new { a.AppointmentDate, a.EndDate })
            .ToListAsync(cancellationToken);

        var slots = new List<AvailableSlotResponse>();
        var duration = TimeSpan.FromMinutes(service.DurationInMinutes);
        var cursor = date.ToDateTime(workingHour.OpenTime, DateTimeKind.Utc);
        var closeDateTime = date.ToDateTime(workingHour.CloseTime, DateTimeKind.Utc);

        while (cursor + duration <= closeDateTime)
        {
            var slotEnd = cursor + duration;
            var overlaps = bookedRanges.Any(b => b.AppointmentDate < slotEnd && b.EndDate > cursor);

            if (cursor > now && !overlaps)
            {
                slots.Add(new AvailableSlotResponse
                {
                    StartTime = cursor,
                    EndTime = slotEnd
                });
            }

            cursor = slotEnd;
        }

        return slots;
    }

    public async Task<AppointmentResponse> BookAsync(
        Guid customerId,
        CreateAppointmentRequest request,
        CancellationToken cancellationToken = default)
    {
        var service = await context.Services
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == request.ServiceId && s.IsActive, cancellationToken);

        if (service is null)
        {
            throw new NotFoundException($"Active service with ID '{request.ServiceId}' was not found.");
        }

        var employee = await context.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(
                e => e.Id == request.EmployeeId && e.ProviderId == service.ProviderId && e.IsActive,
                cancellationToken);

        if (employee is null)
        {
            throw new NotFoundException($"Active employee with ID '{request.EmployeeId}' was not found for this provider.");
        }

        var startDate = request.AppointmentDate;
        var endDate = startDate.AddMinutes(service.DurationInMinutes);
        var dateOnly = DateOnly.FromDateTime(startDate);
        var startTime = TimeOnly.FromDateTime(startDate);
        var endTime = TimeOnly.FromDateTime(endDate);

        // 1. Check ProviderHolidays first
        var isHoliday = await context.ProviderHolidays
            .AnyAsync(h => h.ProviderId == service.ProviderId && h.Date == dateOnly, cancellationToken);

        if (isHoliday)
        {
            throw new BadRequestException("Cannot book an appointment on a scheduled holiday date.");
        }

        // 2. Check WorkingHours second
        var workingHour = await context.WorkingHours
            .AsNoTracking()
            .FirstOrDefaultAsync(
                w => w.ProviderId == service.ProviderId && w.DayOfWeek == dateOnly.DayOfWeek,
                cancellationToken);

        if (workingHour is null || workingHour.IsClosed)
        {
            throw new BadRequestException($"The provider is closed on {dateOnly.DayOfWeek}.");
        }

        if (startTime < workingHour.OpenTime || endTime > workingHour.CloseTime || endDate.Date != startDate.Date)
        {
            throw new BadRequestException(
                $"Appointment must fall within working hours ({workingHour.OpenTime:HH:mm} - {workingHour.CloseTime:HH:mm}).");
        }

        // 3. Check time-range overlap (DB Filtered Unique Index guards concurrent exact inserts)
        var now = DateTime.UtcNow;
        var hasOverlap = await context.Appointments
            .AnyAsync(
                a => a.ServedByEmployeeId == request.EmployeeId &&
                     a.AppointmentDate < endDate &&
                     a.EndDate > startDate &&
                     (a.Status == AppointmentStatus.Confirmed ||
                      a.Status == AppointmentStatus.InProgress ||
                      (a.Status == AppointmentStatus.Pending &&
                       (a.HoldExpiresAt == null || a.HoldExpiresAt > now))),
                cancellationToken);

        if (hasOverlap)
        {
            throw new ConflictException("This time slot overlaps with an existing appointment for the selected employee.");
        }

        var appointment = new Appointment
        {
            CustomerId = customerId,
            ServiceId = service.Id,
            ServedByEmployeeId = employee.Id,
            AppointmentDate = startDate,
            EndDate = endDate,
            PriceAtBooking = service.Price,
            Status = AppointmentStatus.Pending,
            HoldExpiresAt = now.AddMinutes(HoldDurationMinutes),
            CreatedAt = now
        };

        context.Appointments.Add(appointment);
        await context.SaveChangesAsync(cancellationToken);

        var customerName = await context.Customers
            .AsNoTracking()
            .Where(c => c.Id == customerId)
            .Select(c => c.FullName)
            .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;

        logger.LogInformation(
            "Appointment {AppointmentId} held until {HoldExpiresAt} for CustomerId: {CustomerId}",
            appointment.Id,
            appointment.HoldExpiresAt,
            customerId);

        return MapToResponse(appointment, customerName, service.Name, service.ProviderId, employee.FullName);
    }

    public async Task<AppointmentResponse> ConfirmAsync(
        Guid customerId,
        Guid appointmentId,
        CancellationToken cancellationToken = default)
    {
        var appointment = await context.Appointments
            .Include(a => a.Customer)
            .Include(a => a.Service)
            .Include(a => a.ServedByEmployee)
            .FirstOrDefaultAsync(a => a.Id == appointmentId && a.CustomerId == customerId, cancellationToken);

        if (appointment is null)
        {
            throw new NotFoundException($"Appointment with ID '{appointmentId}' was not found.");
        }

        if (appointment.Status != AppointmentStatus.Pending)
        {
            throw new BadRequestException("Only pending appointments can be confirmed.");
        }

        if (appointment.HoldExpiresAt.HasValue && appointment.HoldExpiresAt.Value <= DateTime.UtcNow)
        {
            appointment.Status = AppointmentStatus.Cancelled;
            await context.SaveChangesAsync(cancellationToken);
            throw new BadRequestException("Your 3-minute hold has expired. Please book the slot again.");
        }

        appointment.Status = AppointmentStatus.Confirmed;
        appointment.HoldExpiresAt = null;

        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflictException("This appointment was modified or expired concurrently. Please check its status.");
        }

        logger.LogInformation("Appointment {AppointmentId} confirmed by CustomerId: {CustomerId}", appointmentId, customerId);

        return MapToResponse(
            appointment,
            appointment.Customer.FullName,
            appointment.Service.Name,
            appointment.Service.ProviderId,
            appointment.ServedByEmployee?.FullName);
    }

    public async Task<AppointmentResponse> CancelAsync(
        Guid customerId,
        Guid appointmentId,
        CancellationToken cancellationToken = default)
    {
        var appointment = await context.Appointments
            .Include(a => a.Customer)
            .Include(a => a.Service)
            .Include(a => a.ServedByEmployee)
            .FirstOrDefaultAsync(a => a.Id == appointmentId && a.CustomerId == customerId, cancellationToken);

        if (appointment is null)
        {
            throw new NotFoundException($"Appointment with ID '{appointmentId}' was not found.");
        }

        if (appointment.Status is not (AppointmentStatus.Pending or AppointmentStatus.Confirmed))
        {
            throw new BadRequestException("Only pending or confirmed appointments can be cancelled.");
        }

        appointment.Status = AppointmentStatus.Cancelled;
        appointment.HoldExpiresAt = null;
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Appointment {AppointmentId} cancelled by CustomerId: {CustomerId}", appointmentId, customerId);

        return MapToResponse(
            appointment,
            appointment.Customer.FullName,
            appointment.Service.Name,
            appointment.Service.ProviderId,
            appointment.ServedByEmployee?.FullName);
    }

    public async Task<List<AppointmentResponse>> GetMyAppointmentsAsync(
        Guid customerId,
        CancellationToken cancellationToken = default)
    {
        return await context.Appointments
            .AsNoTracking()
            .Where(a => a.CustomerId == customerId)
            .OrderByDescending(a => a.AppointmentDate)
            .Select(a => new AppointmentResponse
            {
                Id = a.Id,
                CustomerId = a.CustomerId,
                CustomerName = a.Customer.FullName,
                ServiceId = a.ServiceId,
                ServiceName = a.Service.Name,
                ProviderId = a.Service.ProviderId,
                ServedByEmployeeId = a.ServedByEmployeeId,
                EmployeeName = a.ServedByEmployee != null ? a.ServedByEmployee.FullName : null,
                AppointmentDate = a.AppointmentDate,
                EndDate = a.EndDate,
                PriceAtBooking = a.PriceAtBooking,
                Status = a.Status.ToString(),
                HoldExpiresAt = a.HoldExpiresAt,
                CreatedAt = a.CreatedAt
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<List<AppointmentResponse>> GetProviderAppointmentsAsync(
        Guid providerId,
        DateOnly? date = null,
        AppointmentStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        var query = context.Appointments
            .AsNoTracking()
            .Where(a => a.Service.ProviderId == providerId);

        if (date.HasValue)
        {
            var start = date.Value.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            var end = start.AddDays(1);
            query = query.Where(a => a.AppointmentDate >= start && a.AppointmentDate < end);
        }

        if (status.HasValue)
        {
            query = query.Where(a => a.Status == status.Value);
        }

        return await query
            .OrderBy(a => a.AppointmentDate)
            .Select(a => new AppointmentResponse
            {
                Id = a.Id,
                CustomerId = a.CustomerId,
                CustomerName = a.Customer.FullName,
                ServiceId = a.ServiceId,
                ServiceName = a.Service.Name,
                ProviderId = a.Service.ProviderId,
                ServedByEmployeeId = a.ServedByEmployeeId,
                EmployeeName = a.ServedByEmployee != null ? a.ServedByEmployee.FullName : null,
                AppointmentDate = a.AppointmentDate,
                EndDate = a.EndDate,
                PriceAtBooking = a.PriceAtBooking,
                Status = a.Status.ToString(),
                HoldExpiresAt = a.HoldExpiresAt,
                CreatedAt = a.CreatedAt
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<AppointmentResponse> UpdateStatusAsync(
        Guid providerId,
        Guid appointmentId,
        AppointmentStatus status,
        CancellationToken cancellationToken = default)
    {
        var appointment = await context.Appointments
            .Include(a => a.Customer)
            .Include(a => a.Service)
            .Include(a => a.ServedByEmployee)
            .FirstOrDefaultAsync(a => a.Id == appointmentId && a.Service.ProviderId == providerId, cancellationToken);

        if (appointment is null)
        {
            throw new NotFoundException($"Appointment with ID '{appointmentId}' was not found.");
        }

        appointment.Status = status;
        if (status != AppointmentStatus.Pending)
        {
            appointment.HoldExpiresAt = null;
        }

        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Appointment {AppointmentId} status updated to {Status}", appointmentId, status);

        return MapToResponse(
            appointment,
            appointment.Customer.FullName,
            appointment.Service.Name,
            appointment.Service.ProviderId,
            appointment.ServedByEmployee?.FullName);
    }

    private static AppointmentResponse MapToResponse(
        Appointment appointment,
        string customerName,
        string serviceName,
        Guid providerId,
        string? employeeName)
    {
        return new AppointmentResponse
        {
            Id = appointment.Id,
            CustomerId = appointment.CustomerId,
            CustomerName = customerName,
            ServiceId = appointment.ServiceId,
            ServiceName = serviceName,
            ProviderId = providerId,
            ServedByEmployeeId = appointment.ServedByEmployeeId,
            EmployeeName = employeeName,
            AppointmentDate = appointment.AppointmentDate,
            EndDate = appointment.EndDate,
            PriceAtBooking = appointment.PriceAtBooking,
            Status = appointment.Status.ToString(),
            HoldExpiresAt = appointment.HoldExpiresAt,
            CreatedAt = appointment.CreatedAt
        };
    }
}
