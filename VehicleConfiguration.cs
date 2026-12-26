using Contoso.Logistics.Fleet.Api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Contoso.Logistics.Fleet.Api.Infrastructure.Configurations;

internal sealed class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
{
    public void Configure(EntityTypeBuilder<Vehicle> builder)
    {
        builder.ToTable("Vehicle");
        builder.HasKey(v => v.Id);
        builder.Property(v => v.Registration).HasMaxLength(10).IsUnicode(false).IsRequired();
        builder.HasIndex(v => v.Registration).IsUnique();
        builder.Property(v => v.Type).HasConversion<string>().HasMaxLength(20).IsUnicode(false);
        builder.Property(v => v.Status).HasConversion<string>().HasMaxLength(20).IsUnicode(false);
        builder.Property(v => v.HomeDepot).HasMaxLength(40).IsRequired();
        builder.Property(v => v.CurrentShipmentNumber).HasMaxLength(12).IsUnicode(false);
        builder.Property(v => v.RowVersion).IsRowVersion();
    }
}
