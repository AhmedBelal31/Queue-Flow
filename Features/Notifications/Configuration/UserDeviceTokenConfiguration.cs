using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QueueFlow.Features.Notifications.Entities;

namespace QueueFlow.Features.Notifications.Configuration;

public class UserDeviceTokenConfiguration : IEntityTypeConfiguration<UserDeviceToken>
{
    public void Configure(EntityTypeBuilder<UserDeviceToken> builder)
    {
        builder.ToTable("UserDeviceTokens");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.FcmToken)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(d => d.Platform)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(d => new { d.UserId, d.FcmToken })
            .IsUnique()
            .HasDatabaseName("IX_UserDeviceTokens_UserId_FcmToken");

        builder.HasOne(d => d.User)
            .WithMany(u => u.DeviceTokens)
            .HasForeignKey(d => d.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
