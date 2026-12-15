using Microsoft.EntityFrameworkCore;
using QueueFlow.Common.Data;
using QueueFlow.Features.Appointments.Entities;
using QueueFlow.Features.Auth.Entities;
using QueueFlow.Features.Customers.Entities;
using QueueFlow.Features.Employees.Entities;
using QueueFlow.Features.Holidays.Entities;
using QueueFlow.Features.Notifications.Entities;
using QueueFlow.Features.Providers.Entities;
using QueueFlow.Features.Queues.Entities;
using QueueFlow.Features.Services.Entities;
using QueueFlow.Features.Tickets.Entities;
using QueueFlow.Features.WorkingHours.Entities;

namespace QueueFlow.Data;

public class QueueFlowDbContext(DbContextOptions<QueueFlowDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    public DbSet<Provider> Providers => Set<Provider>();

    public DbSet<Service> Services => Set<Service>();

    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<Employee> Employees => Set<Employee>();

    public DbSet<Appointment> Appointments => Set<Appointment>();

    public DbSet<WorkingHour> WorkingHours => Set<WorkingHour>();

    public DbSet<ProviderHoliday> ProviderHolidays => Set<ProviderHoliday>();

    public DbSet<Queue> Queues => Set<Queue>();

    public DbSet<QueueTicket> QueueTickets => Set<QueueTicket>();

    public DbSet<Notification> Notifications => Set<Notification>();

    public DbSet<UserDeviceToken> UserDeviceTokens => Set<UserDeviceToken>();

    
    public override async Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await base.SaveChangesAsync(
                acceptAllChangesOnSuccess,
                cancellationToken);
        }
        catch (DbUpdateException exception)
        {
            var mappedException =
                DatabaseExceptionMapper.TryMap(exception);

            if (mappedException is not null)
                throw mappedException;

            throw;
        }
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        try
        {
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }
        catch (DbUpdateException exception)
        {
            var mappedException =
                DatabaseExceptionMapper.TryMap(exception);

            if (mappedException is not null)
                throw mappedException;

            throw;
        }
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(QueueFlowDbContext).Assembly
        );

        base.OnModelCreating(modelBuilder);
    }
}

/*
ProviderService
    |
    v
QueueFlowDbContext
    |
    v
DatabaseExceptionMapper
    |
    |---- Known Database Error
    |          |
    |          v
    |      AppException
    |
    |---- Unknown Database Error
    |
    v
Original Exception
    |
    v
GlobalExceptionHandler
    |
    v
HTTP Response


 */