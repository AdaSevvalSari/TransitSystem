using TransitSystem.Core.Dtos;
using TransitSystem.Core.Enums;

namespace TransitSystem.Core.Interfaces;

/// <summary>
/// Hat işlemleri (iş kuralları).
/// </summary>
public interface IRouteService
{
    Task<List<RouteDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<RouteDetailDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<RouteDetailDto> CreateAsync(CreateRouteRequest request, CancellationToken cancellationToken = default);

    Task<RouteDetailDto> UpdateAsync(int id, UpdateRouteRequest request, CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<List<PathPointDto>> GetPathAsync(int routeId, Direction direction, CancellationToken cancellationToken = default);
}
