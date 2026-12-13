using TransitSystem.Core.Entities;

namespace TransitSystem.Core.Interfaces;

/// <summary>
/// Durak işlemleri için veritabanı erişimi.
/// </summary>
public interface IStopRepository
{
    Task<List<Stop>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Stop?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Aynı kodda başka bir durak var mı? Güncellemede durağın kendisi <paramref name="exceptId"/> ile hariç tutulur.</summary>
    Task<bool> CodeExistsAsync(string code, int? exceptId = null, CancellationToken cancellationToken = default);

    /// <summary>Durak herhangi bir hattın yönünde kullanılıyor mu?</summary>
    Task<bool> IsUsedInRouteAsync(int id, CancellationToken cancellationToken = default);

    void Add(Stop stop);

    void Remove(Stop stop);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
