using Contoso.Logistics.Fleet.Api.Application;
using Contoso.Logistics.Fleet.Api.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Contoso.Logistics.Fleet.Api.Controllers;

/// <summary>Drivers and their licences.</summary>
[ApiController]
[Route("api/drivers")]
[Produces("application/json")]
public sealed class DriversController : ControllerBase
{
    private readonly DriverService _drivers;

    public DriversController(DriverService drivers)
    {
        _drivers = drivers;
    }

    /// <summary>Lists drivers (active drivers only by default).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<DriverResponse>), StatusCodes.Status200OK)]
    public Task<IReadOnlyList<DriverResponse>> List([FromQuery] bool activeOnly = true, CancellationToken cancellationToken = default) =>
        _drivers.ListAsync(activeOnly, cancellationToken);

    /// <summary>Gets one driver.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(DriverResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public Task<DriverResponse> Get(int id, CancellationToken cancellationToken) =>
        _drivers.GetAsync(id, cancellationToken);

    /// <summary>Adds a driver.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(DriverResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<DriverResponse>> Create(CreateDriverRequest request, CancellationToken cancellationToken)
    {
        DriverResponse driver = await _drivers.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = driver.Id }, driver);
    }

    /// <summary>Deactivates a driver who is not assigned to a vehicle.</summary>
    [HttpPost("{id:int}/deactivation")]
    [ProducesResponseType(typeof(DriverResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public Task<DriverResponse> Deactivate(int id, CancellationToken cancellationToken) =>
        _drivers.DeactivateAsync(id, cancellationToken);
}
