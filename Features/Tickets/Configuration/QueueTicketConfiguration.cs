using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QueueFlow.Features.Tickets.Entities;

namespace QueueFlow.Features.Tickets.Configuration;

public class QueueTicketConfiguration : IEntityTypeConfiguration<QueueTicket>
{
    public void Configure(EntityTypeBuilder<QueueTicket> builder)
    {
        builder.ToTable("QueueTickets");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.TicketNumber)
            .IsRequired();

        builder.Property(t => t.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(t => t.RowVersion)
            .IsRowVersion();

        builder.HasIndex(t => new { t.QueueId, t.TicketNumber })
            .IsUnique()
            .HasDatabaseName("IX_QueueTickets_QueueId_TicketNumber");

        builder.HasOne(t => t.Queue)
            .WithMany(q => q.Tickets)
            .HasForeignKey(t => t.QueueId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.Customer)
            .WithMany(c => c.Tickets)
            .HasForeignKey(t => t.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.ServedByEmployee)
            .WithMany(e => e.ServedTickets)
            .HasForeignKey(t => t.ServedByEmployeeId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
