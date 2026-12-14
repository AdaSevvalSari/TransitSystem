using Microsoft.EntityFrameworkCore;
using TransitSystem.Core.Entities;
using TransitSystem.Core.Interfaces;
using TransitSystem.Infrastructure.Data;

namespace TransitSystem.Infrastructure.Repositories;

public class BusRepository : IBusRepository
{
    private readonly TransitDbContext _db;

    public BusRepository(TransitDbContext db)
    {
        _db = db;
    }

    public Task<List<Bus>> GetAllAsync(int? routeId = null, CancellationToken cancellationToken = default) =>
        _db.Buses
            .AsNoTracking()
            .Include(b => b.Route)
            .Where(b => routeId == null || b.RouteId == routeId)
            .OrderBy(b => b.Plate)
            .ToListAsync(cancellationToken);

    public Task<List<Bus>> GetActiveAsync(CancellationToken cancellationToken = default) =>
        _db.Buses
            .Where(b => b.IsActive)
            .OrderBy(b => b.Id)
            .ToListAsync(cancellationToken);

    public Task<Bus?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _db.Buses
            .Include(b => b.Route)
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _db.SaveChangesAsync(cancellationToken);
}
