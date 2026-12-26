using System.ComponentModel.DataAnnotations;
using Contoso.Logistics.Tracking.Api.Domain;

namespace Contoso.Logistics.Tracking.Api.Contracts;

public sealed record TrackingEventResponse(
    long Id,
    string ShipmentNumber,
    TrackingEventType EventType,
    string Location,
    string? Notes,
    DateTime OccurredUtc,
    DateTime RecordedUtc)
{
    public static TrackingEventResponse From(TrackingEvent e) =>
        new(e.Id, e.ShipmentNumber, e.EventType, e.Location, e.Notes, e.OccurredUtc, e.RecordedUtc);
}

public sealed record ShipmentTimelineResponse(string ShipmentNumber, string Status, string OriginCity, string DestinationCity,
                                              IReadOnlyList<TrackingEventResponse> Events);

public sealed class RecordTrackingEventRequest
{
    [Required]
    public TrackingEventType? EventType { get; init; }

    [Required, StringLength(80)]
    public string Location { get; init; } = string.Empty;

    /// <summary>When the scan happened (UTC). Defaults to now.</summary>
    public DateTime? OccurredUtc { get; init; }

    [StringLength(500)]
    public string? Notes { get; init; }

    /// <summary>Name of the person who signed for the goods; required for Delivered events.</summary>
    [StringLength(100)]
    public string? ReceivedBy { get; init; }
}
