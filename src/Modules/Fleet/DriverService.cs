using Contoso.Logistics.Fleet.Api.Contracts;
using Contoso.Logistics.Fleet.Api.Domain;
using Contoso.Logistics.Fleet.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Contoso.Logistics.Fleet.Api.Application;

public sealed class DriverService
{
    private readonly FleetDbContext _db;
    private readonly TimeProvider _clock;

    public DriverService(FleetDbContext db, TimeProvider clock)
    {
        _db = db;
        _clock = clock;
    }

    public async Task<IReadOnlyList<DriverResponse>> ListAsync(bool activeOnly, CancellationToken cancellationToken)
    {
        IQueryable<Driver> query = _db.Drivers.AsNoTracking();
        if (activeOnly)
        {
            query = query.Where(d => d.IsActive);
        }
        List<Driver> drivers = await query.OrderBy(d => d.FullName).ToListAsync(cancellationToken);
        return drivers.Select(DriverResponse.From).ToList();
    }

    public async Task<DriverResponse> GetAsync(int id, CancellationToken cancellationToken) =>
        DriverResponse.From(await FindAsync(id, cancellationToken));

    public async Task<DriverResponse> CreateAsync(CreateDriverRequest request, CancellationToken cancellationToken)
    {
        string category = request.LicenceCategory.Trim().ToUpperInvariant();
        if (!Driver.KnownCategories.Contains(category))
        {
            throw new BusinessRuleException($"Licence category {category} is not one of {string.Join(", ", Driver.KnownCategories)}.");
        }
        DateOnly today = DateOnly.FromDateTime(_clock.GetUtcNow().UtcDateTime);
        if (request.LicenceExpiry!.Value < today)
        {
            throw new BusinessRuleException("The driving licence has expired.");
        }
        string employeeNumber = request.EmployeeNumber.Trim().ToUpperInvariant();
        if (await _db.Drivers.AnyAsync(d => d.EmployeeNumber == employeeNumber, cancellationToken))
        {
            throw new BusinessRuleException($"Driver {employeeNumber} already exists.");
        }

        var driver = new Driver(employeeNumber, request.FullName.Trim(), category, request.LicenceExpiry.Value, request.Phone?.Trim());
        _db.Drivers.Add(driver);
        await _db.SaveChangesAsync(cancellationToken);
        return DriverResponse.From(driver);
    }

    public async Task<DriverResponse> DeactivateAsync(int id, CancellationToken cancellationToken)
    {
        Driver driver = await FindAsync(id, cancellationToken);
        if (await _db.Vehicles.AnyAsync(v => v.CurrentDriverId == id, cancellationToken))
        {
            throw new BusinessRuleException($"Driver {driver.EmployeeNumber} is assigned to a vehicle and cannot be deactivated.");
        }
        driver.Deactivate();
        await _db.SaveChangesAsync(cancellationToken);
        return DriverResponse.From(driver);
    }

    private async Task<Driver> FindAsync(int id, CancellationToken cancellationToken) =>
        await _db.Drivers.SingleOrDefaultAsync(d => d.Id == id, cancellationToken)
        ?? throw new NotFoundException($"Driver {id} does not exist.");
}
