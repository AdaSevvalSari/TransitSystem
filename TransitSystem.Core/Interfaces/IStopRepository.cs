using TransitSystem.Core.Entities;

namespace TransitSystem.Core.Interfaces;

public interface IStopRepository
{
    Task<List<Stop>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Stop?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    // exceptId: güncellemede durağın kendisi hariç
    Task<bool> CodeExistsAsync(string code, int? exceptId = null, CancellationToken cancellationToken = default);

    Task<bool> IsUsedInRouteAsync(int id, CancellationToken cancellationToken = default);

    void Add(Stop stop);

    void Remove(Stop stop);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
