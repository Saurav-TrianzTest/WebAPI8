namespace Contoso.Logistics.Tracking.Api.Domain;

/// <summary>Which shipment states accept which tracking events.</summary>
public static class TrackingRules
{
    public static void EnsureAllowed(TrackingEventType eventType, string shipmentStatus, string shipmentNumber)
    {
        bool allowed = eventType switch
        {
            TrackingEventType.PickedUp => shipmentStatus == "Assigned",
            TrackingEventType.Delivered => shipmentStatus == "InTransit",
            _ => shipmentStatus == "InTransit"
        };
        if (!allowed)
        {
            throw new BusinessRuleException($"A {eventType} event cannot be recorded for shipment {shipmentNumber}, which is {shipmentStatus}.");
        }
    }
}
