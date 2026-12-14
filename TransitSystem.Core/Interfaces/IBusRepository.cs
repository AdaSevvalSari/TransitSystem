using TransitSystem.Core.Entities;

namespace TransitSystem.Core.Interfaces;

public interface IBusRepository
{
    Task<List<Bus>> GetAllAsync(int? routeId = null, CancellationToken cancellationToken = default);

    // Simülasyonun hareket ettireceği otobüsler.
    Task<List<Bus>> GetActiveAsync(CancellationToken cancellationToken = default);

    Task<Bus?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
