using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QueueFlow.Features.Queues.Entities;

namespace QueueFlow.Features.Queues.Configuration;

public class QueueConfiguration : IEntityTypeConfiguration<Queue>
{
    public void Configure(EntityTypeBuilder<Queue> builder)
    {
        builder.ToTable("Queues");

        builder.HasKey(q => q.Id);

        builder.Property(q => q.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(q => q.QueueDate)
            .IsRequired();

        builder.Property(q => q.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(q => q.CurrentTicketNumber)
            .HasDefaultValue(0);

        builder.Property(q => q.RowVersion)
            .IsRowVersion();

        //Composite Unique Index For Ensure Only One Queue For Specific Service At Day.
        builder.HasIndex(q => new { q.ProviderId, q.ServiceId, q.QueueDate })
            .IsUnique()
            .HasDatabaseName("IX_Queues_ProviderId_ServiceId_QueueDate");

        builder.HasOne(q => q.Provider)
            .WithMany(p => p.Queues)
            .HasForeignKey(q => q.ProviderId)
            .OnDelete(DeleteBehavior.Restrict);


        //One Service Has Many Queues --> Through the days !
        //Only One Queue For Specific Service At Day.
        builder.HasOne(q => q.Service)
            .WithMany(s => s.Queues)
            .HasForeignKey(q => q.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
