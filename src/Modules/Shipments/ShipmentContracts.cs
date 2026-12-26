using System.ComponentModel.DataAnnotations;
using Contoso.Logistics.Shipments.Api.Domain;

namespace Contoso.Logistics.Shipments.Api.Contracts;

public sealed record ShipmentResponse(
    int Id,
    string ShipmentNumber,
    string CustomerReference,
    string ShipperName,
    string ConsigneeName,
    string OriginCity,
    string DestinationCity,
    int DistanceKm,
    int WeightKg,
    ShipmentStatus Status,
    int? VehicleId,
    int? DriverId,
    string? ReceivedBy,
    DateTime BookedUtc,
    DateTime? AssignedUtc,
    DateTime? DispatchedUtc,
    DateTime? DeliveredUtc,
    DateTime? CancelledUtc)
{
    public static ShipmentResponse From(Shipment s) => new(
        s.Id, s.ShipmentNumber, s.CustomerReference, s.ShipperName, s.ConsigneeName, s.OriginCity, s.DestinationCity,
        s.DistanceKm, s.WeightKg, s.Status, s.VehicleId, s.DriverId, s.ReceivedBy,
        s.BookedUtc, s.AssignedUtc, s.DispatchedUtc, s.DeliveredUtc, s.CancelledUtc);
}

public sealed class BookShipmentRequest
{
    [Required, StringLength(40)]
    public string CustomerReference { get; init; } = string.Empty;

    [Required, StringLength(120)]
    public string ShipperName { get; init; } = string.Empty;

    [Required, StringLength(120)]
    public string ConsigneeName { get; init; } = string.Empty;

    [Required, StringLength(60)]
    public string OriginCity { get; init; } = string.Empty;

    [Required, StringLength(60)]
    public string DestinationCity { get; init; } = string.Empty;

    [Range(1, 5000)]
    public int DistanceKm { get; init; }

    [Range(1, 44000)]
    public int WeightKg { get; init; }
}

public sealed class AssignShipmentRequest
{
    [Range(1, int.MaxValue)]
    public int VehicleId { get; init; }

    [Range(1, int.MaxValue)]
    public int DriverId { get; init; }
}

/// <summary>Proof of delivery (sent by the Tracking module with the delivery scan).</summary>
public sealed class DeliverShipmentRequest
{
    [Required, StringLength(100)]
    public string ReceivedBy { get; init; } = string.Empty;
}
