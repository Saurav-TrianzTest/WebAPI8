using System.ComponentModel.DataAnnotations;

namespace Contoso.Logistics.Billing.Api.Infrastructure;

/// <summary>"Billing" configuration section.</summary>
public sealed class BillingOptions
{
    public const string Section = "Billing";

    [Required, StringLength(3, MinimumLength = 3)]
    public string Currency { get; set; } = "GBP";

    [Range(typeof(decimal), "0", "1")]
    public decimal TaxRate { get; set; }

    [Range(0, 120)]
    public int PaymentTermsDays { get; set; } = 30;
}
