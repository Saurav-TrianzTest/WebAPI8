namespace Contoso.Logistics.Billing.Api.Domain;

public enum InvoiceStatus
{
    Draft,
    Issued,
    Paid,
    Void
}

public sealed class Invoice
{
    private Invoice()
    {
    }

    private Invoice(string shipmentNumber, string customerReference, int distanceKm, int weightKg, RateCard rateCard, decimal taxRate, DateTime utcNow)
    {
        ShipmentNumber = shipmentNumber;
        CustomerReference = customerReference;
        DistanceKm = distanceKm;
        WeightKg = weightKg;
        RateCardCode = rateCard.Code;
        Currency = rateCard.Currency;
        BaseCharge = rateCard.BaseCharge;
        DistanceCharge = Money(distanceKm * rateCard.RatePerKm);
        WeightCharge = Money(weightKg * rateCard.RatePerKg);
        NetAmount = BaseCharge + DistanceCharge + WeightCharge;
        TaxRate = taxRate;
        TaxAmount = Money(NetAmount * taxRate);
        GrossAmount = NetAmount + TaxAmount;
        Status = InvoiceStatus.Draft;
        CreatedUtc = utcNow;
    }

    public int Id { get; private set; }

    /// <summary>INV-0000001; computed by the database from the identity value.</summary>
    public string InvoiceNumber { get; private set; } = string.Empty;

    public string ShipmentNumber { get; private set; } = string.Empty;
    public string CustomerReference { get; private set; } = string.Empty;
    public int DistanceKm { get; private set; }
    public int WeightKg { get; private set; }
    public string RateCardCode { get; private set; } = string.Empty;
    public string Currency { get; private set; } = string.Empty;
    public decimal BaseCharge { get; private set; }
    public decimal DistanceCharge { get; private set; }
    public decimal WeightCharge { get; private set; }
    public decimal NetAmount { get; private set; }
    public decimal TaxRate { get; private set; }
    public decimal TaxAmount { get; private set; }
    public decimal GrossAmount { get; private set; }
    public InvoiceStatus Status { get; private set; }
    public DateTime CreatedUtc { get; private set; }
    public DateTime? IssuedUtc { get; private set; }
    public DateOnly? DueDate { get; private set; }
    public DateTime? PaidUtc { get; private set; }
    public string? PaymentReference { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public static Invoice ForDeliveredShipment(string shipmentNumber, string customerReference, int distanceKm, int weightKg,
                                               RateCard rateCard, decimal taxRate, DateTime utcNow) =>
        new(shipmentNumber, customerReference, distanceKm, weightKg, rateCard, taxRate, utcNow);

    public void Issue(int paymentTermsDays, DateTime utcNow)
    {
        if (Status != InvoiceStatus.Draft)
        {
            throw new BusinessRuleException($"Invoice {InvoiceNumber} is {Status}; only draft invoices can be issued.");
        }
        Status = InvoiceStatus.Issued;
        IssuedUtc = utcNow;
        DueDate = DateOnly.FromDateTime(utcNow).AddDays(paymentTermsDays);
    }

    public void MarkPaid(string paymentReference, DateTime utcNow)
    {
        if (Status != InvoiceStatus.Issued)
        {
            throw new BusinessRuleException($"Invoice {InvoiceNumber} is {Status}; only issued invoices can be paid.");
        }
        Status = InvoiceStatus.Paid;
        PaymentReference = paymentReference;
        PaidUtc = utcNow;
    }

    public void MarkVoid()
    {
        if (Status == InvoiceStatus.Paid || Status == InvoiceStatus.Void)
        {
            throw new BusinessRuleException($"Invoice {InvoiceNumber} is {Status} and cannot be voided.");
        }
        Status = InvoiceStatus.Void;
    }

    private static decimal Money(decimal amount) => Math.Round(amount, 2, MidpointRounding.AwayFromZero);
}
