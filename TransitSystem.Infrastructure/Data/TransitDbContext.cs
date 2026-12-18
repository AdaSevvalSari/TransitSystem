using Microsoft.EntityFrameworkCore;
using TransitSystem.Core.Entities;

namespace TransitSystem.Infrastructure.Data;

public class TransitDbContext : DbContext
{
    public TransitDbContext(DbContextOptions<TransitDbContext> options) : base(options) { }

    public DbSet<Route> Routes => Set<Route>();
    public DbSet<RouteDirection> RouteDirections => Set<RouteDirection>();
    public DbSet<Stop> Stops => Set<Stop>();
    public DbSet<RouteStop> RouteStops => Set<RouteStop>();
    public DbSet<RoutePath> RoutePaths => Set<RoutePath>();
    public DbSet<Bus> Buses => Set<Bus>();
    public DbSet<BusPosition> BusPositions => Set<BusPosition>();
    public DbSet<BusCurrentPosition> BusCurrentPositions => Set<BusCurrentPosition>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // id'ler SERIAL / BIGSERIAL
        modelBuilder.UseSerialColumns();

        // Configurations klasöründeki ayarlar
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TransitDbContext).Assembly);
    }
}
