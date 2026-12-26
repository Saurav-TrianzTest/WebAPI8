using Contoso.Logistics.Tracking.Api.Application;
using Contoso.Logistics.Tracking.Api.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Contoso.Logistics.Tracking.Api.Controllers;

/// <summary>Shipment tracking events (handheld scanners and carrier integrations).</summary>
[ApiController]
[Route("api/tracking")]
[Produces("application/json")]
public sealed class TrackingController : ControllerBase
{
    private readonly TrackingService _tracking;

    public TrackingController(TrackingService tracking)
    {
        _tracking = tracking;
    }

    /// <summary>Gets the shipment status and its tracking events in time order.</summary>
    [HttpGet("{shipmentNumber}/events")]
    [ProducesResponseType(typeof(ShipmentTimelineResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public Task<ShipmentTimelineResponse> GetTimeline(string shipmentNumber, CancellationToken cancellationToken) =>
        _tracking.GetTimelineAsync(shipmentNumber, cancellationToken);

    /// <summary>Records a tracking event; PickedUp dispatches and Delivered delivers the shipment.</summary>
    [HttpPost("{shipmentNumber}/events")]
    [ProducesResponseType(typeof(TrackingEventResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<TrackingEventResponse>> Record(string shipmentNumber, RecordTrackingEventRequest request, CancellationToken cancellationToken)
    {
        TrackingEventResponse recorded = await _tracking.RecordAsync(shipmentNumber, request, cancellationToken);
        return CreatedAtAction(nameof(GetTimeline), new { shipmentNumber = recorded.ShipmentNumber }, recorded);
    }
}
