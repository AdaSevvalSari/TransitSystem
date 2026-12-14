using TransitSystem.Core.Entities;
using TransitSystem.Core.Enums;

namespace TransitSystem.Core.Interfaces;

public interface IRouteRepository
{
    Task<List<Route>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Route?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Route?> GetWithDirectionsAsync(int id, CancellationToken cancellationToken = default);

    // exceptId: güncellemede hattın kendisi hariç
    Task<bool> CodeExistsAsync(string code, int? exceptId = null, CancellationToken cancellationToken = default);

    Task<bool> HasBusesAsync(int id, CancellationToken cancellationToken = default);

    Task<RouteDirection?> GetDirectionWithStopsAsync(int routeId, Direction direction, CancellationToken cancellationToken = default);

    // Yön yoksa null.
    Task<List<RoutePath>?> GetPathAsync(int routeId, Direction direction, CancellationToken cancellationToken = default);

    // Sırayı yeniden yazar: eksikler silinir, yeniler eklenir, numaralar 1'den başlar.
    Task SaveStopOrderAsync(RouteDirection direction, IReadOnlyList<RouteStop> orderedStops, CancellationToken cancellationToken = default);

    void Add(Route route);

    void Remove(Route route);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
