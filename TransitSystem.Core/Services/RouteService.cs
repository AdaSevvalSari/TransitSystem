using TransitSystem.Core.Dtos;
using TransitSystem.Core.Entities;
using TransitSystem.Core.Enums;
using TransitSystem.Core.Exceptions;
using TransitSystem.Core.Interfaces;
using TransitSystem.Core.Mappings;

namespace TransitSystem.Core.Services;

public class RouteService : IRouteService
{
    private readonly IRouteRepository _routes;

    public RouteService(IRouteRepository routes)
    {
        _routes = routes;
    }

    public async Task<List<RouteDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var routes = await _routes.GetAllAsync(cancellationToken);
        return routes.Select(r => r.ToDto()).ToList();
    }

    public async Task<RouteDetailDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var route = await _routes.GetWithDirectionsAsync(id, cancellationToken)
                    ?? throw ServiceErrors.RouteNotFound(id);

        return route.ToDetailDto();
    }

    public async Task<RouteDetailDto> CreateAsync(CreateRouteRequest request, CancellationToken cancellationToken = default)
    {
        var code = request.Code.Trim();
        await EnsureCodeIsFreeAsync(code, null, cancellationToken);

        var route = new Route
        {
            Code = code,
            Name = request.Name.Trim(),
            Color = request.Color // boşsa veritabanı varsayılanı (#1976d2) kullanılır
        };

        // Her hattın bir gidiş ve bir dönüş yönü olur; duraklar bu yönlere eklenir.
        route.Directions.Add(new RouteDirection { Direction = Direction.Outbound, Name = request.OutboundName.Trim() });
        route.Directions.Add(new RouteDirection { Direction = Direction.Return, Name = request.ReturnName.Trim() });

        _routes.Add(route);
        await _routes.SaveChangesAsync(cancellationToken);

        return route.ToDetailDto();
    }

    public async Task<RouteDetailDto> UpdateAsync(int id, UpdateRouteRequest request, CancellationToken cancellationToken = default)
    {
        var route = await _routes.GetWithDirectionsAsync(id, cancellationToken)
                    ?? throw ServiceErrors.RouteNotFound(id);

        var code = request.Code.Trim();
        await EnsureCodeIsFreeAsync(code, id, cancellationToken);

        route.Code = code;
        route.Name = request.Name.Trim();
        route.Color = request.Color ?? route.Color;
        route.IsActive = request.IsActive;

        await _routes.SaveChangesAsync(cancellationToken);

        return route.ToDetailDto();
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var route = await _routes.GetByIdAsync(id, cancellationToken)
                    ?? throw ServiceErrors.RouteNotFound(id);

        // Otobüsü olan hat silinemez.
        if (await _routes.HasBusesAsync(id, cancellationToken))
            throw new ConflictException("route_has_buses", "Hatta otobüs var",
                "Bu hatta çalışan otobüs olduğu için silinemez.");

        // Yönler, yönlerdeki durak sıraları ve güzergâh noktaları veritabanında cascade ile silinir.
        // Durakların kendisi silinmez, başka hatlarda kullanılabilirler.
        _routes.Remove(route);
        await _routes.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<PathPointDto>> GetPathAsync(int routeId, Direction direction, CancellationToken cancellationToken = default)
    {
        ServiceErrors.EnsureValidDirection(direction);

        var path = await _routes.GetPathAsync(routeId, direction, cancellationToken);
        if (path is null)
        {
            if (await _routes.GetByIdAsync(routeId, cancellationToken) is null)
                throw ServiceErrors.RouteNotFound(routeId);

            throw ServiceErrors.DirectionNotFound(routeId, direction);
        }

        return path.Select(p => p.ToDto()).ToList();
    }

    private async Task EnsureCodeIsFreeAsync(string code, int? exceptId, CancellationToken cancellationToken)
    {
        if (await _routes.CodeExistsAsync(code, exceptId, cancellationToken))
            throw new ConflictException("route_code_exists", "Hat kodu kullanılıyor", $"'{code}' kodlu bir hat zaten var.");
    }
}
