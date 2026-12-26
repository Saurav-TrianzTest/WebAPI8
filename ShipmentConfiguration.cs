using Contoso.Logistics.Shipments.Api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Contoso.Logistics.Shipments.Api.Infrastructure.Configurations;

internal sealed class ShipmentConfiguration : IEntityTypeConfiguration<Shipment>
{
    public void Configure(EntityTypeBuilder<Shipment> builder)
    {
        builder.ToTable("Shipment");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.ShipmentNumber)
            .HasMaxLength(12)
            .IsUnicode(false)
            .HasComputedColumnSql("CAST('SHP-' + RIGHT('0000000' + CAST([Id] AS varchar(10)), 7) AS varchar(12))", stored: true);
        builder.HasIndex(s => s.ShipmentNumber).IsUnique();
        builder.Property(s => s.CustomerReference).HasMaxLength(40).IsRequired();
        builder.Property(s => s.ShipperName).HasMaxLength(120).IsRequired();
        builder.Property(s => s.ConsigneeName).HasMaxLength(120).IsRequired();
        builder.Property(s => s.OriginCity).HasMaxLength(60).IsRequired();
        builder.Property(s => s.DestinationCity).HasMaxLength(60).IsRequired();
        builder.Property(s => s.Status).HasConversion<string>().HasMaxLength(20).IsUnicode(false);
        builder.Property(s => s.ReceivedBy).HasMaxLength(100);
        builder.Property(s => s.RowVersion).IsRowVersion();
        builder.HasIndex(s => new { s.Status, s.BookedUtc });
    }
}
