using Contoso.Logistics.Fleet.Api.Contracts;
using Contoso.Logistics.Fleet.Api.Domain;
using Contoso.Logistics.Fleet.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Contoso.Logistics.Fleet.Api.Application;

public sealed class VehicleService
{
    private readonly FleetDbContext _db;
    private readonly TimeProvider _clock;
    private readonly ILogger<VehicleService> _logger;

    public VehicleService(FleetDbContext db, TimeProvider clock, ILogger<VehicleService> logger)
    {
        _db = db;
        _clock = clock;
        _logger = logger;
    }

    public async Task<PagedResponse<VehicleResponse>> ListAsync(VehicleStatus? status, int? minCapacityKg, int page, int pageSize, CancellationToken cancellationToken)
    {
        IQueryable<Vehicle> query = _db.Vehicles.AsNoTracking();
        if (status is not null)
        {
            query = query.Where(v => v.Status == status);
        }
        if (minCapacityKg is not null)
        {
            query = query.Where(v => v.CapacityKg >= minCapacityKg);
        }

        int total = await query.CountAsync(cancellationToken);
        List<Vehicle> items = await query
            .OrderBy(v => v.Registration)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        return new PagedResponse<VehicleResponse>(items.Select(VehicleResponse.From).ToList(), page, pageSize, total);
    }

    public async Task<VehicleResponse> GetAsync(int id, CancellationToken cancellationToken) =>
        VehicleResponse.From(await FindAsync(id, cancellationToken));

    public async Task<VehicleResponse> RegisterAsync(RegisterVehicleRequest request, CancellationToken cancellationToken)
    {
        string registration = request.Registration.Trim().ToUpperInvariant();
        if (await _db.Vehicles.AnyAsync(v => v.Registration == registration, cancellationToken))
        {
            throw new BusinessRuleException($"Vehicle {registration} is already registered.");
        }

        var vehicle = new Vehicle(registration, request.Type!.Value, request.CapacityKg, request.HomeDepot.Trim(), _clock.GetUtcNow().UtcDateTime);
        _db.Vehicles.Add(vehicle);
        await _db.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Vehicle {Registration} registered with id {VehicleId}", vehicle.Registration, vehicle.Id);
        return VehicleResponse.From(vehicle);
    }

    public async Task<VehicleResponse> AssignAsync(int id, AssignVehicleRequest request, CancellationToken cancellationToken)
    {
        Vehicle vehicle = await FindAsync(id, cancellationToken);
        Driver driver = await _db.Drivers.SingleOrDefaultAsync(d => d.Id == request.DriverId, cancellationToken)
                        ?? throw new BusinessRuleException($"Driver {request.DriverId} does not exist.");

        if (await _db.Vehicles.AnyAsync(v => v.CurrentDriverId == driver.Id && v.Id != vehicle.Id, cancellationToken))
        {
            throw new BusinessRuleException($"Driver {driver.EmployeeNumber} is already assigned to another vehicle.");
        }

        DateTime now = _clock.GetUtcNow().UtcDateTime;
        vehicle.Assign(request.ShipmentNumber.Trim().ToUpperInvariant(), driver, DateOnly.FromDateTime(now), now);
        await _db.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Vehicle {Registration} assigned to shipment {ShipmentNumber}", vehicle.Registration, vehicle.CurrentShipmentNumber);
        return VehicleResponse.From(vehicle);
    }

    public async Task<VehicleResponse> ReleaseAsync(int id, ReleaseVehicleRequest request, CancellationToken cancellationToken)
    {
        Vehicle vehicle = await FindAsync(id, cancellationToken);
        vehicle.Release(request.ShipmentNumber.Trim().ToUpperInvariant(), _clock.GetUtcNow().UtcDateTime);
        await _db.SaveChangesAsync(cancellationToken);
        return VehicleResponse.From(vehicle);
    }

    public async Task<VehicleResponse> SetMaintenanceAsync(int id, bool inMaintenance, CancellationToken cancellationToken)
    {
        Vehicle vehicle = await FindAsync(id, cancellationToken);
        DateTime now = _clock.GetUtcNow().UtcDateTime;
        if (inMaintenance)
        {
            vehicle.SendToMaintenance(now);
        }
        else
        {
            vehicle.ReturnToService(now);
        }
        await _db.SaveChangesAsync(cancellationToken);
        return VehicleResponse.From(vehicle);
    }

    private async Task<Vehicle> FindAsync(int id, CancellationToken cancellationToken) =>
        await _db.Vehicles.SingleOrDefaultAsync(v => v.Id == id, cancellationToken)
        ?? throw new NotFoundException($"Vehicle {id} does not exist.");
}
