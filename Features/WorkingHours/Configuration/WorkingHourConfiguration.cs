using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QueueFlow.Features.WorkingHours.Entities;

namespace QueueFlow.Features.WorkingHours.Configuration;

public class WorkingHourConfiguration : IEntityTypeConfiguration<WorkingHour>
{
    public void Configure(EntityTypeBuilder<WorkingHour> builder)
    {
        builder.ToTable("WorkingHours");

        builder.HasKey(w => w.Id);

        builder.Property(w => w.DayOfWeek)
            .HasConversion<int>()
            .IsRequired();

        builder.HasIndex(w => new { w.ProviderId, w.DayOfWeek })
            .IsUnique()
            .HasDatabaseName("IX_WorkingHours_ProviderId_DayOfWeek");

        builder.HasOne(w => w.Provider)
            .WithMany(p => p.WorkingHours)
            .HasForeignKey(w => w.ProviderId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
