using Contoso.Logistics.Fleet.Api.Application;
using Contoso.Logistics.Fleet.Api.Contracts;
using Contoso.Logistics.Fleet.Api.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Contoso.Logistics.Fleet.Api.Controllers;

/// <summary>Fleet vehicles and their assignment to shipments.</summary>
[ApiController]
[Route("api/vehicles")]
[Produces("application/json")]
public sealed class VehiclesController : ControllerBase
{
    private readonly VehicleService _vehicles;

    public VehiclesController(VehicleService vehicles)
    {
        _vehicles = vehicles;
    }

    /// <summary>Lists vehicles, optionally filtered by status and minimum capacity.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResponse<VehicleResponse>), StatusCodes.Status200OK)]
    public Task<PagedResponse<VehicleResponse>> List(
        [FromQuery] VehicleStatus? status,
        [FromQuery] int? minCapacityKg,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default) =>
        _vehicles.ListAsync(status, minCapacityKg, Math.Max(1, page), Math.Clamp(pageSize, 1, 200), cancellationToken);

    /// <summary>Gets one vehicle.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(VehicleResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public Task<VehicleResponse> Get(int id, CancellationToken cancellationToken) =>
        _vehicles.GetAsync(id, cancellationToken);

    /// <summary>Registers a new vehicle.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(VehicleResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<VehicleResponse>> Register(RegisterVehicleRequest request, CancellationToken cancellationToken)
    {
        VehicleResponse vehicle = await _vehicles.RegisterAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = vehicle.Id }, vehicle);
    }

    /// <summary>Assigns the vehicle and a driver to a shipment (called by the Shipments module).</summary>
    [HttpPost("{id:int}/assignments")]
    [ProducesResponseType(typeof(VehicleResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public Task<VehicleResponse> Assign(int id, AssignVehicleRequest request, CancellationToken cancellationToken) =>
        _vehicles.AssignAsync(id, request, cancellationToken);

    /// <summary>Releases the vehicle after delivery or cancellation (called by the Shipments module).</summary>
    [HttpPost("{id:int}/release")]
    [ProducesResponseType(typeof(VehicleResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public Task<VehicleResponse> Release(int id, ReleaseVehicleRequest request, CancellationToken cancellationToken) =>
        _vehicles.ReleaseAsync(id, request, cancellationToken);

    /// <summary>Takes an available vehicle out of service for maintenance.</summary>
    [HttpPost("{id:int}/maintenance")]
    [ProducesResponseType(typeof(VehicleResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public Task<VehicleResponse> StartMaintenance(int id, CancellationToken cancellationToken) =>
        _vehicles.SetMaintenanceAsync(id, inMaintenance: true, cancellationToken);

    /// <summary>Returns a vehicle from maintenance to service.</summary>
    [HttpDelete("{id:int}/maintenance")]
    [ProducesResponseType(typeof(VehicleResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public Task<VehicleResponse> EndMaintenance(int id, CancellationToken cancellationToken) =>
        _vehicles.SetMaintenanceAsync(id, inMaintenance: false, cancellationToken);
}
