using Contoso.Logistics.Shipments.Api.Application;
using Contoso.Logistics.Shipments.Api.Contracts;
using Contoso.Logistics.Shipments.Api.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Contoso.Logistics.Shipments.Api.Controllers;

/// <summary>Shipment booking and lifecycle.</summary>
[ApiController]
[Route("api/shipments")]
[Produces("application/json")]
public sealed class ShipmentsController : ControllerBase
{
    private readonly ShipmentService _shipments;

    public ShipmentsController(ShipmentService shipments)
    {
        _shipments = shipments;
    }

    /// <summary>Lists shipments, newest first.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResponse<ShipmentResponse>), StatusCodes.Status200OK)]
    public Task<PagedResponse<ShipmentResponse>> List(
        [FromQuery] ShipmentStatus? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default) =>
        _shipments.ListAsync(status, Math.Max(1, page), Math.Clamp(pageSize, 1, 200), cancellationToken);

    /// <summary>Gets a shipment by id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ShipmentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public Task<ShipmentResponse> Get(int id, CancellationToken cancellationToken) =>
        _shipments.GetAsync(id, cancellationToken);

    /// <summary>Gets a shipment by its number (used by the Tracking and Billing modules).</summary>
    [HttpGet("by-number/{shipmentNumber}")]
    [ProducesResponseType(typeof(ShipmentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public Task<ShipmentResponse> GetByNumber(string shipmentNumber, CancellationToken cancellationToken) =>
        _shipments.GetByNumberAsync(shipmentNumber, cancellationToken);

    /// <summary>Books a shipment.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ShipmentResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ShipmentResponse>> Book(BookShipmentRequest request, CancellationToken cancellationToken)
    {
        ShipmentResponse shipment = await _shipments.BookAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = shipment.Id }, shipment);
    }

    /// <summary>Assigns a vehicle and driver from the Fleet module.</summary>
    [HttpPost("{id:int}/assignment")]
    [ProducesResponseType(typeof(ShipmentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status503ServiceUnavailable)]
    public Task<ShipmentResponse> Assign(int id, AssignShipmentRequest request, CancellationToken cancellationToken) =>
        _shipments.AssignAsync(id, request, cancellationToken);

    /// <summary>Marks the shipment as picked up (called by the Tracking module on the pick-up scan).</summary>
    [HttpPost("{id:int}/dispatch")]
    [ProducesResponseType(typeof(ShipmentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public Task<ShipmentResponse> Dispatch(int id, CancellationToken cancellationToken) =>
        _shipments.DispatchAsync(id, cancellationToken);

    /// <summary>Records proof of delivery and releases the vehicle (called by the Tracking module).</summary>
    [HttpPost("{id:int}/delivery")]
    [ProducesResponseType(typeof(ShipmentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public Task<ShipmentResponse> Deliver(int id, DeliverShipmentRequest request, CancellationToken cancellationToken) =>
        _shipments.DeliverAsync(id, request, cancellationToken);

    /// <summary>Cancels a booked or assigned shipment.</summary>
    [HttpPost("{id:int}/cancellation")]
    [ProducesResponseType(typeof(ShipmentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public Task<ShipmentResponse> Cancel(int id, CancellationToken cancellationToken) =>
        _shipments.CancelAsync(id, cancellationToken);
}
