using Microsoft.EntityFrameworkCore;
using TransitSystem.Core.Entities;

namespace TransitSystem.Infrastructure.Data;

/// <summary>
/// Uygulamanın veritabanı bağlamı.
/// </summary>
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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Rapordaki gibi id sütunları SERIAL / BIGSERIAL olsun.
        modelBuilder.UseSerialColumns();

        // Configurations klasöründeki tüm tablo ayarlarını uygula.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TransitDbContext).Assembly);
    }
}
