namespace Contoso.Logistics.Fleet.Api.Domain;

public sealed class Driver
{
    private static readonly Dictionary<VehicleType, string[]> RequiredCategories = new()
    {
        [VehicleType.Van] = new[] { "B", "C1", "C", "CE" },
        [VehicleType.RigidTruck] = new[] { "C", "CE" },
        [VehicleType.Articulated] = new[] { "CE" }
    };

    private Driver()
    {
    }

    public Driver(string employeeNumber, string fullName, string licenceCategory, DateOnly licenceExpiry, string? phone)
    {
        EmployeeNumber = employeeNumber;
        FullName = fullName;
        LicenceCategory = licenceCategory;
        LicenceExpiry = licenceExpiry;
        Phone = phone;
        IsActive = true;
    }

    public int Id { get; private set; }
    public string EmployeeNumber { get; private set; } = string.Empty;
    public string FullName { get; private set; } = string.Empty;
    public string LicenceCategory { get; private set; } = string.Empty;
    public DateOnly LicenceExpiry { get; private set; }
    public string? Phone { get; private set; }
    public bool IsActive { get; private set; }

    public static IReadOnlyCollection<string> KnownCategories { get; } = new[] { "B", "C1", "C", "CE" };

    public bool CanDrive(VehicleType type, DateOnly today) =>
        IsActive && LicenceExpiry >= today && RequiredCategories[type].Contains(LicenceCategory);

    public void Deactivate()
    {
        if (!IsActive)
        {
            throw new BusinessRuleException($"Driver {EmployeeNumber} is already inactive.");
        }
        IsActive = false;
    }
}
