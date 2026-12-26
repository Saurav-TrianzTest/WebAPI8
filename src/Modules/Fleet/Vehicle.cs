namespace Contoso.Logistics.Fleet.Api.Domain;

public sealed class Vehicle
{
    private Vehicle()
    {
    }

    public Vehicle(string registration, VehicleType type, int capacityKg, string homeDepot, DateTime utcNow)
    {
        Registration = registration;
        Type = type;
        CapacityKg = capacityKg;
        HomeDepot = homeDepot;
        Status = VehicleStatus.Available;
        CreatedUtc = utcNow;
        ModifiedUtc = utcNow;
    }

    public int Id { get; private set; }
    public string Registration { get; private set; } = string.Empty;
    public VehicleType Type { get; private set; }
    public int CapacityKg { get; private set; }
    public string HomeDepot { get; private set; } = string.Empty;
    public VehicleStatus Status { get; private set; }
    public string? CurrentShipmentNumber { get; private set; }
    public int? CurrentDriverId { get; private set; }
    public DateTime CreatedUtc { get; private set; }
    public DateTime ModifiedUtc { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public void Assign(string shipmentNumber, Driver driver, DateOnly today, DateTime utcNow)
    {
        if (Status != VehicleStatus.Available)
        {
            throw new BusinessRuleException($"Vehicle {Registration} is {Status} and cannot take shipment {shipmentNumber}.");
        }
        if (!driver.CanDrive(Type, today))
        {
            throw new BusinessRuleException($"Driver {driver.EmployeeNumber} is not licensed for a {Type} or the licence has expired.");
        }

        Status = VehicleStatus.Assigned;
        CurrentShipmentNumber = shipmentNumber;
        CurrentDriverId = driver.Id;
        ModifiedUtc = utcNow;
    }

    public void Release(string shipmentNumber, DateTime utcNow)
    {
        if (Status != VehicleStatus.Assigned || !string.Equals(CurrentShipmentNumber, shipmentNumber, StringComparison.OrdinalIgnoreCase))
        {
            throw new BusinessRuleException($"Vehicle {Registration} is not assigned to shipment {shipmentNumber}.");
        }

        Status = VehicleStatus.Available;
        CurrentShipmentNumber = null;
        CurrentDriverId = null;
        ModifiedUtc = utcNow;
    }

    public void SendToMaintenance(DateTime utcNow)
    {
        if (Status != VehicleStatus.Available)
        {
            throw new BusinessRuleException($"Vehicle {Registration} is {Status}; only available vehicles can go to maintenance.");
        }
        Status = VehicleStatus.Maintenance;
        ModifiedUtc = utcNow;
    }

    public void ReturnToService(DateTime utcNow)
    {
        if (Status != VehicleStatus.Maintenance)
        {
            throw new BusinessRuleException($"Vehicle {Registration} is not in maintenance.");
        }
        Status = VehicleStatus.Available;
        ModifiedUtc = utcNow;
    }
}
