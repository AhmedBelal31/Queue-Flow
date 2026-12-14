using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QueueFlow.Features.Holidays.Entities;

namespace QueueFlow.Features.Holidays.Configuration;

public class ProviderHolidayConfiguration : IEntityTypeConfiguration<ProviderHoliday>
{
    public void Configure(EntityTypeBuilder<ProviderHoliday> builder)
    {
        builder.ToTable("ProviderHolidays");

        builder.HasKey(h => h.Id);

        builder.Property(h => h.Date)
            .IsRequired();

        builder.Property(h => h.Reason)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasIndex(h => new { h.ProviderId, h.Date })
            .IsUnique()
            .HasDatabaseName("IX_ProviderHolidays_ProviderId_Date");

        builder.HasOne(h => h.Provider)
            .WithMany(p => p.Holidays)
            .HasForeignKey(h => h.ProviderId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
