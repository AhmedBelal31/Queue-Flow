using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QueueFlow.Features.Employees.Entities;

namespace QueueFlow.Features.Employees.Configuration;

public class EmployeeConfiguration
    : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.ToTable("Employees");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.FullName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(e => e.JobTitle)
            .HasMaxLength(100);

        builder.HasMany(e => e.Appointments)
            .WithOne(a => a.ServedByEmployee)
            .HasForeignKey(a => a.ServedByEmployeeId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);
    }
}