using Microsoft.EntityFrameworkCore;
using TransitSystem.Core.Entities;
using TransitSystem.Core.Enums;
using TransitSystem.Core.Interfaces;
using TransitSystem.Infrastructure.Data;

namespace TransitSystem.Infrastructure.Repositories;

public class RouteRepository : IRouteRepository
{
    private readonly TransitDbContext _db;

    public RouteRepository(TransitDbContext db)
    {
        _db = db;
    }

    public Task<List<Route>> GetAllAsync(CancellationToken cancellationToken = default) =>
        _db.Routes
            .AsNoTracking()
            .OrderBy(r => r.Code)
            .ToListAsync(cancellationToken);

    public Task<Route?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _db.Routes.FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

    public Task<Route?> GetWithDirectionsAsync(int id, CancellationToken cancellationToken = default) =>
        _db.Routes
            .Include(r => r.Directions)
                .ThenInclude(d => d.Stops)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

    public Task<bool> CodeExistsAsync(string code, int? exceptId = null, CancellationToken cancellationToken = default) =>
        _db.Routes.AnyAsync(r => r.Code == code && r.Id != exceptId, cancellationToken);

    public Task<bool> HasBusesAsync(int id, CancellationToken cancellationToken = default) =>
        _db.Buses.AnyAsync(b => b.RouteId == id, cancellationToken);

    public Task<RouteDirection?> GetDirectionWithStopsAsync(int routeId, Direction direction, CancellationToken cancellationToken = default) =>
        _db.RouteDirections
            .Include(d => d.Stops)
                .ThenInclude(rs => rs.Stop)
            .FirstOrDefaultAsync(d => d.RouteId == routeId && d.Direction == direction, cancellationToken);

    public async Task<List<RoutePath>?> GetPathAsync(int routeId, Direction direction, CancellationToken cancellationToken = default)
    {
        var directionId = await _db.RouteDirections
            .Where(d => d.RouteId == routeId && d.Direction == direction)
            .Select(d => (int?)d.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (directionId is null)
            return null;

        return await _db.RoutePaths
            .AsNoTracking()
            .Where(p => p.RouteDirectionId == directionId)
            .OrderBy(p => p.SequenceNo)
            .ToListAsync(cancellationToken);
    }

    public async Task SaveStopOrderAsync(RouteDirection direction, IReadOnlyList<RouteStop> orderedStops, CancellationToken cancellationToken = default)
    {
        // (route_direction_id, sequence_no) benzersiz olduğu için numaralar tek adımda kaydırılamaz
        // (örn. 3 -> 4 yapılırken 4 hâlâ duruyor olabilir). Bu yüzden iki adımda yapılır:
        // önce mevcut kayıtlara geçici eksi numaralar verilir, sonra 1, 2, 3... olarak son hâli yazılır.
        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);

        var removed = direction.Stops.Where(s => !orderedStops.Contains(s)).ToList();
        _db.RouteStops.RemoveRange(removed);

        var existing = orderedStops.Where(s => s.Id != 0).ToList();
        for (var i = 0; i < existing.Count; i++)
            existing[i].SequenceNo = -(i + 1);

        await _db.SaveChangesAsync(cancellationToken);

        for (var i = 0; i < orderedStops.Count; i++)
        {
            orderedStops[i].SequenceNo = i + 1;
            if (orderedStops[i].Id == 0)
                direction.Stops.Add(orderedStops[i]);
        }

        await _db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    public void Add(Route route) => _db.Routes.Add(route);

    public void Remove(Route route) => _db.Routes.Remove(route);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _db.SaveChangesAsync(cancellationToken);
}
