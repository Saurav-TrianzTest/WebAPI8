using Contoso.Logistics.Tracking.Api.Contracts;
using Contoso.Logistics.Tracking.Api.Domain;
using Contoso.Logistics.Tracking.Api.Infrastructure;
using Contoso.Logistics.Tracking.Api.Infrastructure.Clients;
using Microsoft.EntityFrameworkCore;

namespace Contoso.Logistics.Tracking.Api.Application;

/// <summary>
/// Records tracking events. The pick-up scan dispatches the shipment and the delivery scan delivers it in the
/// Shipments module, which in turn releases the vehicle in the Fleet module.
/// </summary>
public sealed class TrackingService
{
    private static readonly TimeSpan ClockSkew = TimeSpan.FromMinutes(5);

    private readonly TrackingDbContext _db;
    private readonly ShipmentsClient _shipments;
    private readonly TimeProvider _clock;
    private readonly ILogger<TrackingService> _logger;

    public TrackingService(TrackingDbContext db, ShipmentsClient shipments, TimeProvider clock, ILogger<TrackingService> logger)
    {
        _db = db;
        _shipments = shipments;
        _clock = clock;
        _logger = logger;
    }

    public async Task<ShipmentTimelineResponse> GetTimelineAsync(string shipmentNumber, CancellationToken cancellationToken)
    {
        ShipmentSnapshot shipment = await GetShipmentAsync(shipmentNumber, cancellationToken);
        List<TrackingEvent> events = await _db.Events.AsNoTracking()
            .Where(e => e.ShipmentNumber == shipment.ShipmentNumber)
            .OrderBy(e => e.OccurredUtc)
            .ThenBy(e => e.Id)
            .ToListAsync(cancellationToken);
        return new ShipmentTimelineResponse(shipment.ShipmentNumber, shipment.Status, shipment.OriginCity, shipment.DestinationCity,
            events.Select(TrackingEventResponse.From).ToList());
    }

    public async Task<TrackingEventResponse> RecordAsync(string shipmentNumber, RecordTrackingEventRequest request, CancellationToken cancellationToken)
    {
        DateTime now = _clock.GetUtcNow().UtcDateTime;
        DateTime occurred = request.OccurredUtc?.ToUniversalTime() ?? now;
        if (occurred > now + ClockSkew)
        {
            throw new BusinessRuleException("A tracking event cannot be in the future.");
        }

        TrackingEventType eventType = request.EventType!.Value;
        if (eventType == TrackingEventType.Delivered && string.IsNullOrWhiteSpace(request.ReceivedBy))
        {
            throw new BusinessRuleException("A delivery scan needs the name of the person who signed for the goods.");
        }

        ShipmentSnapshot shipment = await GetShipmentAsync(shipmentNumber, cancellationToken);
        TrackingRules.EnsureAllowed(eventType, shipment.Status, shipment.ShipmentNumber);

        // status-changing scans are applied in the Shipments module first
        if (eventType == TrackingEventType.PickedUp)
        {
            await _shipments.DispatchAsync(shipment.Id, cancellationToken);
        }
        else if (eventType == TrackingEventType.Delivered)
        {
            await _shipments.DeliverAsync(shipment.Id, request.ReceivedBy!.Trim(), cancellationToken);
        }

        var trackingEvent = new TrackingEvent(shipment.ShipmentNumber, eventType, request.Location.Trim(), request.Notes?.Trim(), occurred, now);
        _db.Events.Add(trackingEvent);
        await _db.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("{EventType} recorded for shipment {ShipmentNumber} at {Location}", eventType, shipment.ShipmentNumber, trackingEvent.Location);
        return TrackingEventResponse.From(trackingEvent);
    }

    private async Task<ShipmentSnapshot> GetShipmentAsync(string shipmentNumber, CancellationToken cancellationToken) =>
        await _shipments.GetByNumberAsync(shipmentNumber.Trim().ToUpperInvariant(), cancellationToken)
        ?? throw new NotFoundException($"Shipment {shipmentNumber} does not exist.");
}
