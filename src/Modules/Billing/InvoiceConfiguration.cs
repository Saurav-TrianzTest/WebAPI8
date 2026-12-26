using Contoso.Logistics.Billing.Api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Contoso.Logistics.Billing.Api.Infrastructure.Configurations;

internal sealed class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
{
    public void Configure(EntityTypeBuilder<Invoice> builder)
    {
        builder.ToTable("Invoice");
        builder.HasKey(i => i.Id);
        builder.Property(i => i.InvoiceNumber)
            .HasMaxLength(12)
            .IsUnicode(false)
            .HasComputedColumnSql("CAST('INV-' + RIGHT('0000000' + CAST([Id] AS varchar(10)), 7) AS varchar(12))", stored: true);
        builder.HasIndex(i => i.InvoiceNumber).IsUnique();
        builder.Property(i => i.ShipmentNumber).HasMaxLength(12).IsUnicode(false).IsRequired();
        builder.Property(i => i.CustomerReference).HasMaxLength(40).IsRequired();
        builder.Property(i => i.RateCardCode).HasMaxLength(20).IsUnicode(false).IsRequired();
        builder.Property(i => i.Currency).HasMaxLength(3).IsFixedLength().IsUnicode(false).IsRequired();
        builder.Property(i => i.BaseCharge).HasPrecision(19, 2);
        builder.Property(i => i.DistanceCharge).HasPrecision(19, 2);
        builder.Property(i => i.WeightCharge).HasPrecision(19, 2);
        builder.Property(i => i.NetAmount).HasPrecision(19, 2);
        builder.Property(i => i.TaxRate).HasPrecision(5, 4);
        builder.Property(i => i.TaxAmount).HasPrecision(19, 2);
        builder.Property(i => i.GrossAmount).HasPrecision(19, 2);
        builder.Property(i => i.Status).HasConversion<string>().HasMaxLength(20).IsUnicode(false);
        builder.Property(i => i.PaymentReference).HasMaxLength(40);
        builder.Property(i => i.RowVersion).IsRowVersion();
        builder.HasIndex(i => i.ShipmentNumber);
    }
}
