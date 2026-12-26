using System.ComponentModel.DataAnnotations;
using Contoso.Logistics.Billing.Api.Domain;

namespace Contoso.Logistics.Billing.Api.Contracts;

public sealed record InvoiceResponse(
    int Id,
    string InvoiceNumber,
    string ShipmentNumber,
    string CustomerReference,
    string RateCardCode,
    string Currency,
    decimal BaseCharge,
    decimal DistanceCharge,
    decimal WeightCharge,
    decimal NetAmount,
    decimal TaxRate,
    decimal TaxAmount,
    decimal GrossAmount,
    InvoiceStatus Status,
    DateTime CreatedUtc,
    DateTime? IssuedUtc,
    DateOnly? DueDate,
    DateTime? PaidUtc,
    string? PaymentReference)
{
    public static InvoiceResponse From(Invoice i) => new(
        i.Id, i.InvoiceNumber, i.ShipmentNumber, i.CustomerReference, i.RateCardCode, i.Currency,
        i.BaseCharge, i.DistanceCharge, i.WeightCharge, i.NetAmount, i.TaxRate, i.TaxAmount, i.GrossAmount,
        i.Status, i.CreatedUtc, i.IssuedUtc, i.DueDate, i.PaidUtc, i.PaymentReference);
}

public sealed record RateCardResponse(int Id, string Code, decimal BaseCharge, decimal RatePerKm, decimal RatePerKg,
                                      string Currency, DateOnly ValidFrom, DateOnly? ValidTo)
{
    public static RateCardResponse From(RateCard r) =>
        new(r.Id, r.Code, r.BaseCharge, r.RatePerKm, r.RatePerKg, r.Currency, r.ValidFrom, r.ValidTo);
}

public sealed class CreateInvoiceRequest
{
    [Required, StringLength(12)]
    public string ShipmentNumber { get; init; } = string.Empty;
}

public sealed class PayInvoiceRequest
{
    [Required, StringLength(40)]
    public string PaymentReference { get; init; } = string.Empty;
}

public sealed class CreateRateCardRequest
{
    [Required, StringLength(20)]
    public string Code { get; init; } = string.Empty;

    [Range(typeof(decimal), "0", "100000")]
    public decimal BaseCharge { get; init; }

    [Range(typeof(decimal), "0", "1000")]
    public decimal RatePerKm { get; init; }

    [Range(typeof(decimal), "0", "1000")]
    public decimal RatePerKg { get; init; }

    [Required]
    public DateOnly? ValidFrom { get; init; }

    public DateOnly? ValidTo { get; init; }
}
