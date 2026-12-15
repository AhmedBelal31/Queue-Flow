using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QueueFlow.Features.Providers.Entities;

namespace QueueFlow.Features.Providers.Configuration;

public class ProviderConfiguration
    : IEntityTypeConfiguration<Provider>
{
    public void Configure(EntityTypeBuilder<Provider> builder)
    {
        builder.ToTable("Providers");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(p => p.Description)
            .HasMaxLength(500);

        builder.Property(p => p.PhoneNumber)
            .HasMaxLength(20);

        builder.HasIndex(p => p.PhoneNumber).IsUnique().HasDatabaseName("IX_Providers_PhoneNumber");
        
          

        builder.Property(p => p.Address)
            .HasMaxLength(250);

        builder.Property(p => p.IsActive)
            .HasDefaultValue(true);

        builder.Property(p => p.NoShowTimeoutMinutes)
            .HasDefaultValue(2);

        // One Provider has many Services
        builder.HasMany(p => p.Services)
            .WithOne(s => s.Provider)
            .HasForeignKey(s => s.ProviderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(p => p.Employees)
            .WithOne(e => e.Provider)
            .HasForeignKey(e => e.ProviderId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}