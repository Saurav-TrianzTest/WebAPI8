using Contoso.Logistics.Shipments.Api.Contracts;
using Contoso.Logistics.Shipments.Api.Domain;
using Contoso.Logistics.Shipments.Api.Infrastructure;
using Contoso.Logistics.Shipments.Api.Infrastructure.Clients;
using Microsoft.EntityFrameworkCore;

namespace Contoso.Logistics.Shipments.Api.Application;

/// <summary>Shipment lifecycle. Vehicle availability, capacity and driver checks belong to the Fleet module.</summary>
public sealed class ShipmentService
{
    private readonly ShipmentsDbContext _db;
    private readonly FleetClient _fleet;
    private readonly TimeProvider _clock;
    private readonly ILogger<ShipmentService> _logger;

    public ShipmentService(ShipmentsDbContext db, FleetClient fleet, TimeProvider clock, ILogger<ShipmentService> logger)
    {
        _db = db;
        _fleet = fleet;
        _clock = clock;
        _logger = logger;
    }

    public async Task<PagedResponse<ShipmentResponse>> ListAsync(ShipmentStatus? status, int page, int pageSize, CancellationToken cancellationToken)
    {
        IQueryable<Shipment> query = _db.Shipments.AsNoTracking();
        if (status is not null)
        {
            query = query.Where(s => s.Status == status);
        }

        int total = await query.CountAsync(cancellationToken);
        List<Shipment> items = await query
            .OrderByDescending(s => s.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        return new PagedResponse<ShipmentResponse>(items.Select(ShipmentResponse.From).ToList(), page, pageSize, total);
    }

    public async Task<ShipmentResponse> GetAsync(int id, CancellationToken cancellationToken) =>
        ShipmentResponse.From(await FindAsync(id, cancellationToken));

    public async Task<ShipmentResponse> GetByNumberAsync(string shipmentNumber, CancellationToken cancellationToken)
    {
        string number = shipmentNumber.Trim().ToUpperInvariant();
        Shipment shipment = await _db.Shipments.AsNoTracking().SingleOrDefaultAsync(s => s.ShipmentNumber == number, cancellationToken)
                            ?? throw new NotFoundException($"Shipment {number} does not exist.");
        return ShipmentResponse.From(shipment);
    }

    public async Task<ShipmentResponse> BookAsync(BookShipmentRequest request, CancellationToken cancellationToken)
    {
        var shipment = new Shipment(
            request.CustomerReference.Trim(), request.ShipperName.Trim(), request.ConsigneeName.Trim(),
            request.OriginCity.Trim(), request.DestinationCity.Trim(), request.DistanceKm, request.WeightKg,
            _clock.GetUtcNow().UtcDateTime);
        _db.Shipments.Add(shipment);
        await _db.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Shipment {ShipmentNumber} booked for {CustomerReference}", shipment.ShipmentNumber, shipment.CustomerReference);
        return ShipmentResponse.From(shipment);
    }

    public async Task<ShipmentResponse> AssignAsync(int id, AssignShipmentRequest request, CancellationToken cancellationToken)
    {
        Shipment shipment = await FindAsync(id, cancellationToken);
        shipment.EnsureCanBeAssigned();

        FleetVehicle vehicle = await _fleet.GetVehicleAsync(request.VehicleId, cancellationToken)
                               ?? throw new BusinessRuleException($"Vehicle {request.VehicleId} does not exist in the fleet.");
        if (vehicle.CapacityKg < shipment.WeightKg)
        {
            throw new BusinessRuleException(
                $"Vehicle {vehicle.Registration} carries {vehicle.CapacityKg} kg; shipment {shipment.ShipmentNumber} weighs {shipment.WeightKg} kg.");
        }

        // Fleet checks availability and the driver's licence and reserves the vehicle.
        await _fleet.AssignAsync(vehicle.Id, shipment.ShipmentNumber, request.DriverId, cancellationToken);

        shipment.Assign(vehicle.Id, request.DriverId, _clock.GetUtcNow().UtcDateTime);
        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            // compensate: give the vehicle back before reporting the failure
            await _fleet.ReleaseAsync(vehicle.Id, shipment.ShipmentNumber, CancellationToken.None);
            throw;
        }

        _logger.LogInformation("Shipment {ShipmentNumber} assigned to vehicle {Registration}", shipment.ShipmentNumber, vehicle.Registration);
        return ShipmentResponse.From(shipment);
    }

    public async Task<ShipmentResponse> DispatchAsync(int id, CancellationToken cancellationToken)
    {
        Shipment shipment = await FindAsync(id, cancellationToken);
        shipment.Dispatch(_clock.GetUtcNow().UtcDateTime);
        await _db.SaveChangesAsync(cancellationToken);
        return ShipmentResponse.From(shipment);
    }

    public async Task<ShipmentResponse> DeliverAsync(int id, DeliverShipmentRequest request, CancellationToken cancellationToken)
    {
        Shipment shipment = await FindAsync(id, cancellationToken);
        shipment.Deliver(request.ReceivedBy.Trim(), _clock.GetUtcNow().UtcDateTime);
        await _db.SaveChangesAsync(cancellationToken);

        await _fleet.ReleaseAsync(shipment.VehicleId!.Value, shipment.ShipmentNumber, cancellationToken);
        _logger.LogInformation("Shipment {ShipmentNumber} delivered, received by {ReceivedBy}", shipment.ShipmentNumber, shipment.ReceivedBy);
        return ShipmentResponse.From(shipment);
    }

    public async Task<ShipmentResponse> CancelAsync(int id, CancellationToken cancellationToken)
    {
        Shipment shipment = await FindAsync(id, cancellationToken);
        int? assignedVehicle = shipment.Status == ShipmentStatus.Assigned ? shipment.VehicleId : null;
        shipment.Cancel(_clock.GetUtcNow().UtcDateTime);
        await _db.SaveChangesAsync(cancellationToken);

        if (assignedVehicle is not null)
        {
            await _fleet.ReleaseAsync(assignedVehicle.Value, shipment.ShipmentNumber, cancellationToken);
        }
        return ShipmentResponse.From(shipment);
    }

    private async Task<Shipment> FindAsync(int id, CancellationToken cancellationToken) =>
        await _db.Shipments.SingleOrDefaultAsync(s => s.Id == id, cancellationToken)
        ?? throw new NotFoundException($"Shipment {id} does not exist.");
}
