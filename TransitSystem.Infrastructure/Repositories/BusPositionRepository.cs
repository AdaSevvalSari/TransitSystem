using Microsoft.EntityFrameworkCore;
using TransitSystem.Core.Entities;
using TransitSystem.Core.Interfaces;
using TransitSystem.Infrastructure.Data;

namespace TransitSystem.Infrastructure.Repositories;

public class BusPositionRepository : IBusPositionRepository
{
    private readonly TransitDbContext _db;

    public BusPositionRepository(TransitDbContext db)
    {
        _db = db;
    }

    // Tek SaveChanges = tek transaction; geçmiş ve güncel konum birlikte yazılır.
    public async Task SaveStepAsync(IReadOnlyList<BusPosition> positions, CancellationToken cancellationToken = default)
    {
        var busIds = positions.Select(p => p.BusId).ToList();
        var buses = await _db.Buses.Where(b => busIds.Contains(b.Id)).ToDictionaryAsync(b => b.Id, cancellationToken);
        var current = await _db.BusCurrentPositions
            .Where(c => busIds.Contains(c.BusId))
            .ToDictionaryAsync(c => c.BusId, cancellationToken);

        foreach (var position in positions)
        {
            _db.BusPositions.Add(position);

            if (!current.TryGetValue(position.BusId, out var row))
            {
                row = new BusCurrentPosition { BusId = position.BusId };
                _db.BusCurrentPositions.Add(row);
            }

            row.Latitude = position.Latitude;
            row.Longitude = position.Longitude;
            row.Heading = position.Heading;
            row.SpeedKmh = position.SpeedKmh;
            row.Direction = position.Direction;
            row.RecordedAt = position.RecordedAt;

            if (buses.TryGetValue(position.BusId, out var bus))
                bus.Direction = position.Direction;
        }

        await _db.SaveChangesAsync(cancellationToken);
    }

    public Task<BusPosition?> GetLatestAsync(int busId, CancellationToken cancellationToken = default) =>
        _db.BusPositions
            .AsNoTracking()
            .Where(p => p.BusId == busId)
            .OrderByDescending(p => p.RecordedAt)
            .FirstOrDefaultAsync(cancellationToken);

    // LINQ tüm tabloyu tarıyordu; LATERAL ile index'ten otobüs başına tek satır okunuyor.
    public Task<List<BusPosition>> GetLatestForActiveBusesAsync(int? routeId = null, CancellationToken cancellationToken = default) =>
        _db.BusPositions
            .FromSql($"""
                SELECT p.*
                FROM buses AS b
                CROSS JOIN LATERAL (
                    SELECT *
                    FROM bus_positions
                    WHERE bus_id = b.id
                    ORDER BY recorded_at DESC
                    LIMIT 1
                ) AS p
                WHERE b.is_active
                """)
            .Where(p => routeId == null || p.Bus.RouteId == routeId)
            .Include(p => p.Bus)
                .ThenInclude(b => b.Route)
            .AsNoTracking()
            .OrderBy(p => p.BusId)
            .ToListAsync(cancellationToken);

    public Task<List<BusCurrentPosition>> GetCurrentForActiveBusesAsync(int? routeId = null, CancellationToken cancellationToken = default) =>
        _db.BusCurrentPositions
            .AsNoTracking()
            .Include(c => c.Bus)
                .ThenInclude(b => b.Route)
            .Where(c => c.Bus.IsActive && (routeId == null || c.Bus.RouteId == routeId))
            .OrderBy(c => c.BusId)
            .ToListAsync(cancellationToken);

    public Task<List<BusPosition>> GetHistoryAsync(int busId, DateTime since, CancellationToken cancellationToken = default) =>
        _db.BusPositions
            .AsNoTracking()
            .Where(p => p.BusId == busId && p.RecordedAt >= since)
            .OrderBy(p => p.RecordedAt)
            .ToListAsync(cancellationToken);
}
