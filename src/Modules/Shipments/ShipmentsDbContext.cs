using Contoso.Logistics.Shipments.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace Contoso.Logistics.Shipments.Api.Infrastructure;

public sealed class ShipmentsDbContext : DbContext
{
    public const string Schema = "shipments";

    public ShipmentsDbContext(DbContextOptions<ShipmentsDbContext> options)
        : base(options)
    {
    }

    public DbSet<Shipment> Shipments => Set<Shipment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ShipmentsDbContext).Assembly);
    }
}
