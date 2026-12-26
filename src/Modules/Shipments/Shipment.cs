namespace Contoso.Logistics.Shipments.Api.Domain;

public sealed class Shipment
{
    private Shipment()
    {
    }

    public Shipment(string customerReference, string shipperName, string consigneeName, string originCity,
                    string destinationCity, int distanceKm, int weightKg, DateTime utcNow)
    {
        CustomerReference = customerReference;
        ShipperName = shipperName;
        ConsigneeName = consigneeName;
        OriginCity = originCity;
        DestinationCity = destinationCity;
        DistanceKm = distanceKm;
        WeightKg = weightKg;
        Status = ShipmentStatus.Booked;
        BookedUtc = utcNow;
    }

    public int Id { get; private set; }

    /// <summary>SHP-0000001; computed by the database from the identity value.</summary>
    public string ShipmentNumber { get; private set; } = string.Empty;

    public string CustomerReference { get; private set; } = string.Empty;
    public string ShipperName { get; private set; } = string.Empty;
    public string ConsigneeName { get; private set; } = string.Empty;
    public string OriginCity { get; private set; } = string.Empty;
    public string DestinationCity { get; private set; } = string.Empty;
    public int DistanceKm { get; private set; }
    public int WeightKg { get; private set; }
    public ShipmentStatus Status { get; private set; }
    public int? VehicleId { get; private set; }
    public int? DriverId { get; private set; }
    public string? ReceivedBy { get; private set; }
    public DateTime BookedUtc { get; private set; }
    public DateTime? AssignedUtc { get; private set; }
    public DateTime? DispatchedUtc { get; private set; }
    public DateTime? DeliveredUtc { get; private set; }
    public DateTime? CancelledUtc { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public void EnsureCanBeAssigned()
    {
        if (Status != ShipmentStatus.Booked)
        {
            throw new BusinessRuleException($"Shipment {ShipmentNumber} is {Status}; only booked shipments can be assigned.");
        }
    }

    public void Assign(int vehicleId, int driverId, DateTime utcNow)
    {
        EnsureCanBeAssigned();
        VehicleId = vehicleId;
        DriverId = driverId;
        Status = ShipmentStatus.Assigned;
        AssignedUtc = utcNow;
    }

    public void Dispatch(DateTime utcNow)
    {
        if (Status != ShipmentStatus.Assigned)
        {
            throw new BusinessRuleException($"Shipment {ShipmentNumber} is {Status}; it must be assigned before it is picked up.");
        }
        Status = ShipmentStatus.InTransit;
        DispatchedUtc = utcNow;
    }

    public void Deliver(string receivedBy, DateTime utcNow)
    {
        if (Status != ShipmentStatus.InTransit)
        {
            throw new BusinessRuleException($"Shipment {ShipmentNumber} is {Status}; only shipments in transit can be delivered.");
        }
        Status = ShipmentStatus.Delivered;
        ReceivedBy = receivedBy;
        DeliveredUtc = utcNow;
    }

    public void Cancel(DateTime utcNow)
    {
        if (Status is not (ShipmentStatus.Booked or ShipmentStatus.Assigned))
        {
            throw new BusinessRuleException($"Shipment {ShipmentNumber} is {Status} and can no longer be cancelled.");
        }
        Status = ShipmentStatus.Cancelled;
        CancelledUtc = utcNow;
    }
}
