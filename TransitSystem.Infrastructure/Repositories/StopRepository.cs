using Microsoft.EntityFrameworkCore;
using TransitSystem.Core.Entities;
using TransitSystem.Core.Interfaces;
using TransitSystem.Infrastructure.Data;

namespace TransitSystem.Infrastructure.Repositories;

public class StopRepository : IStopRepository
{
    private readonly TransitDbContext _db;

    public StopRepository(TransitDbContext db)
    {
        _db = db;
    }

    public Task<List<Stop>> GetAllAsync(CancellationToken cancellationToken = default) =>
        _db.Stops
            .AsNoTracking()
            .OrderBy(s => s.Code)
            .ToListAsync(cancellationToken);

    public Task<Stop?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _db.Stops.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

    public Task<bool> CodeExistsAsync(string code, int? exceptId = null, CancellationToken cancellationToken = default) =>
        _db.Stops.AnyAsync(s => s.Code == code && s.Id != exceptId, cancellationToken);

    public Task<bool> IsUsedInRouteAsync(int id, CancellationToken cancellationToken = default) =>
        _db.RouteStops.AnyAsync(rs => rs.StopId == id, cancellationToken);

    public void Add(Stop stop) => _db.Stops.Add(stop);

    public void Remove(Stop stop) => _db.Stops.Remove(stop);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _db.SaveChangesAsync(cancellationToken);
}
