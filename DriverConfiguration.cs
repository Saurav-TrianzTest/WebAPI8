using Contoso.Logistics.Fleet.Api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Contoso.Logistics.Fleet.Api.Infrastructure.Configurations;

internal sealed class DriverConfiguration : IEntityTypeConfiguration<Driver>
{
    public void Configure(EntityTypeBuilder<Driver> builder)
    {
        builder.ToTable("Driver");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.EmployeeNumber).HasMaxLength(10).IsUnicode(false).IsRequired();
        builder.HasIndex(d => d.EmployeeNumber).IsUnique();
        builder.Property(d => d.FullName).HasMaxLength(100).IsRequired();
        builder.Property(d => d.LicenceCategory).HasMaxLength(3).IsUnicode(false).IsRequired();
        builder.Property(d => d.Phone).HasMaxLength(30).IsUnicode(false);
    }
}
