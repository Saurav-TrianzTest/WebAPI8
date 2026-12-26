using Contoso.Logistics.Billing.Api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Contoso.Logistics.Billing.Api.Infrastructure.Configurations;

internal sealed class RateCardConfiguration : IEntityTypeConfiguration<RateCard>
{
    public void Configure(EntityTypeBuilder<RateCard> builder)
    {
        builder.ToTable("RateCard");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Code).HasMaxLength(20).IsUnicode(false).IsRequired();
        builder.HasIndex(r => r.Code).IsUnique();
        builder.Property(r => r.BaseCharge).HasPrecision(19, 4);
        builder.Property(r => r.RatePerKm).HasPrecision(19, 4);
        builder.Property(r => r.RatePerKg).HasPrecision(19, 4);
        builder.Property(r => r.Currency).HasMaxLength(3).IsFixedLength().IsUnicode(false).IsRequired();
    }
}
