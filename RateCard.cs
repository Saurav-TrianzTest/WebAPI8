namespace Contoso.Logistics.Billing.Api.Domain;

/// <summary>Tariff: base charge plus a rate per kilometre and per kilogram, valid for a date range.</summary>
public sealed class RateCard
{
    private RateCard()
    {
    }

    public RateCard(string code, decimal baseCharge, decimal ratePerKm, decimal ratePerKg, string currency, DateOnly validFrom, DateOnly? validTo)
    {
        Code = code;
        BaseCharge = baseCharge;
        RatePerKm = ratePerKm;
        RatePerKg = ratePerKg;
        Currency = currency;
        ValidFrom = validFrom;
        ValidTo = validTo;
    }

    public int Id { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public decimal BaseCharge { get; private set; }
    public decimal RatePerKm { get; private set; }
    public decimal RatePerKg { get; private set; }
    public string Currency { get; private set; } = string.Empty;
    public DateOnly ValidFrom { get; private set; }
    public DateOnly? ValidTo { get; private set; }

    public bool AppliesOn(DateOnly date) => ValidFrom <= date && (ValidTo is null || date <= ValidTo);
}
