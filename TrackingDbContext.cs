using Contoso.Logistics.Tracking.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace Contoso.Logistics.Tracking.Api.Infrastructure;

public sealed class TrackingDbContext : DbContext
{
    public const string Schema = "tracking";

    public TrackingDbContext(DbContextOptions<TrackingDbContext> options)
        : base(options)
    {
    }

    public DbSet<TrackingEvent> Events => Set<TrackingEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TrackingDbContext).Assembly);
    }
}
