using Contoso.Logistics.Fleet.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace Contoso.Logistics.Fleet.Api.Infrastructure;

public sealed class FleetDbContext : DbContext
{
    public const string Schema = "fleet";

    public FleetDbContext(DbContextOptions<FleetDbContext> options)
        : base(options)
    {
    }

    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Driver> Drivers => Set<Driver>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FleetDbContext).Assembly);
    }
}
