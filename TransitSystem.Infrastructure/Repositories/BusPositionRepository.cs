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

    public void AddRange(IEnumerable<BusPosition> positions) => _db.BusPositions.AddRange(positions);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _db.SaveChangesAsync(cancellationToken);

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

    public Task<List<BusPosition>> GetHistoryAsync(int busId, DateTime since, CancellationToken cancellationToken = default) =>
        _db.BusPositions
            .AsNoTracking()
            .Where(p => p.BusId == busId && p.RecordedAt >= since)
            .OrderBy(p => p.RecordedAt)
            .ToListAsync(cancellationToken);
}
