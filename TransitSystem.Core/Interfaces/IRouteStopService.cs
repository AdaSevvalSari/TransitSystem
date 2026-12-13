using TransitSystem.Core.Dtos;
using TransitSystem.Core.Enums;

namespace TransitSystem.Core.Interfaces;

/// <summary>
/// Hattın bir yönündeki sıralı duraklar (route_stops) için iş kuralları.
/// </summary>
public interface IRouteStopService
{
    Task<List<RouteStopDto>> GetStopsAsync(int routeId, Direction direction, CancellationToken cancellationToken = default);

    Task<List<RouteStopDto>> AddStopAsync(int routeId, Direction direction, AddRouteStopRequest request, CancellationToken cancellationToken = default);

    Task<List<RouteStopDto>> RemoveStopAsync(int routeId, Direction direction, int sequenceNo, CancellationToken cancellationToken = default);
}
