namespace Contoso.Logistics.Tracking.Api.Domain;

public enum TrackingEventType
{
    PickedUp,
    Departed,
    Arrived,
    Delayed,
    Delivered
}

/// <summary>A scan or status report for a shipment. Events are immutable once recorded.</summary>
public sealed class TrackingEvent
{
    private TrackingEvent()
    {
    }

    public TrackingEvent(string shipmentNumber, TrackingEventType eventType, string location, string? notes, DateTime occurredUtc, DateTime recordedUtc)
    {
        ShipmentNumber = shipmentNumber;
        EventType = eventType;
        Location = location;
        Notes = notes;
        OccurredUtc = occurredUtc;
        RecordedUtc = recordedUtc;
    }

    public long Id { get; private set; }
    public string ShipmentNumber { get; private set; } = string.Empty;
    public TrackingEventType EventType { get; private set; }
    public string Location { get; private set; } = string.Empty;
    public string? Notes { get; private set; }
    public DateTime OccurredUtc { get; private set; }
    public DateTime RecordedUtc { get; private set; }
}
