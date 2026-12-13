using Microsoft.EntityFrameworkCore;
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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(QueueFlowDbContext).Assembly
        );

        base.OnModelCreating(modelBuilder);
    }
}