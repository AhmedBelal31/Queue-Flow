using Microsoft.EntityFrameworkCore;
using QueueFlow.Common.Database;
using QueueFlow.Features.Providers;
using QueueFlow.Features.Services;
using QueueFlow.Features.Customers;
using QueueFlow.Features.Employees;
using QueueFlow.Features.Appointments;
using QueueFlow.Features.Providers.Data.Entity;

namespace QueueFlow.Data;

public class QueueFlowDbContext(DbContextOptions<QueueFlowDbContext> options) : DbContext(options)
{
    public DbSet<Provider> Providers => Set<Provider>();

    public DbSet<Service> Services => Set<Service>();

    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<Employee> Employees => Set<Employee>();

    public DbSet<Appointment> Appointments => Set<Appointment>();

    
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