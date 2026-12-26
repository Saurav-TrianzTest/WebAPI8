using System.ComponentModel.DataAnnotations;
using Contoso.Logistics.Fleet.Api.Domain;

namespace Contoso.Logistics.Fleet.Api.Contracts;

public sealed record VehicleResponse(
    int Id,
    string Registration,
    VehicleType Type,
    int CapacityKg,
    string HomeDepot,
    VehicleStatus Status,
    string? CurrentShipmentNumber,
    int? CurrentDriverId,
    DateTime ModifiedUtc)
{
    public static VehicleResponse From(Vehicle vehicle) => new(
        vehicle.Id, vehicle.Registration, vehicle.Type, vehicle.CapacityKg, vehicle.HomeDepot,
        vehicle.Status, vehicle.CurrentShipmentNumber, vehicle.CurrentDriverId, vehicle.ModifiedUtc);
}

public sealed class RegisterVehicleRequest
{
    [Required, StringLength(10, MinimumLength = 2), RegularExpression("^[A-Za-z0-9 ]+$")]
    public string Registration { get; init; } = string.Empty;

    [Required]
    public VehicleType? Type { get; init; }

    [Range(100, 44000)]
    public int CapacityKg { get; init; }

    [Required, StringLength(40)]
    public string HomeDepot { get; init; } = string.Empty;
}

/// <summary>Sent by the Shipments module when a shipment is assigned to a vehicle.</summary>
public sealed class AssignVehicleRequest
{
    [Required, StringLength(12)]
    public string ShipmentNumber { get; init; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int DriverId { get; init; }
}

/// <summary>Sent by the Shipments module when the shipment is delivered or cancelled.</summary>
public sealed class ReleaseVehicleRequest
{
    [Required, StringLength(12)]
    public string ShipmentNumber { get; init; } = string.Empty;
}
