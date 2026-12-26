using System.ComponentModel.DataAnnotations;
using Contoso.Logistics.Fleet.Api.Domain;

namespace Contoso.Logistics.Fleet.Api.Contracts;

public sealed record DriverResponse(
    int Id,
    string EmployeeNumber,
    string FullName,
    string LicenceCategory,
    DateOnly LicenceExpiry,
    string? Phone,
    bool IsActive)
{
    public static DriverResponse From(Driver driver) => new(
        driver.Id, driver.EmployeeNumber, driver.FullName, driver.LicenceCategory, driver.LicenceExpiry, driver.Phone, driver.IsActive);
}

public sealed class CreateDriverRequest
{
    [Required, StringLength(10), RegularExpression("^E[0-9]{5}$", ErrorMessage = "Employee numbers look like E01234.")]
    public string EmployeeNumber { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string FullName { get; init; } = string.Empty;

    [Required, StringLength(3)]
    public string LicenceCategory { get; init; } = string.Empty;

    [Required]
    public DateOnly? LicenceExpiry { get; init; }

    [Phone, StringLength(30)]
    public string? Phone { get; init; }
}
