using Contoso.Logistics.Tracking.Api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Contoso.Logistics.Tracking.Api.Infrastructure.Configurations;

internal sealed class TrackingEventConfiguration : IEntityTypeConfiguration<TrackingEvent>
{
    public void Configure(EntityTypeBuilder<TrackingEvent> builder)
    {
        builder.ToTable("TrackingEvent");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.ShipmentNumber).HasMaxLength(12).IsUnicode(false).IsRequired();
        builder.Property(e => e.EventType).HasConversion<string>().HasMaxLength(20).IsUnicode(false);
        builder.Property(e => e.Location).HasMaxLength(80).IsRequired();
        builder.Property(e => e.Notes).HasMaxLength(500);
        builder.HasIndex(e => new { e.ShipmentNumber, e.OccurredUtc });
    }
}
