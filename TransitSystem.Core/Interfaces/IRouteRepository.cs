using TransitSystem.Core.Entities;
using TransitSystem.Core.Enums;

namespace TransitSystem.Core.Interfaces;

/// <summary>
/// Hat, yön, yöne bağlı duraklar ve güzergâh noktaları için veritabanı işlemleri.
/// </summary>
public interface IRouteRepository
{
    Task<List<Route>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Route?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Hattı yönleri ve yönlerdeki duraklarla birlikte getirir.</summary>
    Task<Route?> GetWithDirectionsAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Aynı kodda başka bir hat var mı? Güncellemede hattın kendisi <paramref name="exceptId"/> ile hariç tutulur.</summary>
    Task<bool> CodeExistsAsync(string code, int? exceptId = null, CancellationToken cancellationToken = default);

    Task<bool> HasBusesAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Hattın bir yönünü, yöndeki duraklarla (durak bilgisi dahil) birlikte getirir.</summary>
    Task<RouteDirection?> GetDirectionWithStopsAsync(int routeId, Direction direction, CancellationToken cancellationToken = default);

    /// <summary>Hattın bir yönünün güzergâh noktalarını sıra numarasına göre getirir. Yön yoksa null döner.</summary>
    Task<List<RoutePath>?> GetPathAsync(int routeId, Direction direction, CancellationToken cancellationToken = default);

    /// <summary>
    /// Yöndeki durakları verilen sırayla kaydeder: listede olmayanlar silinir, yeni olanlar eklenir,
    /// sıra numaraları 1, 2, 3... olarak yeniden verilir.
    /// </summary>
    Task SaveStopOrderAsync(RouteDirection direction, IReadOnlyList<RouteStop> orderedStops, CancellationToken cancellationToken = default);

    void Add(Route route);

    void Remove(Route route);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
