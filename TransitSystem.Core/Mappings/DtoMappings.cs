using TransitSystem.Core.Dtos;
using TransitSystem.Core.Entities;

namespace TransitSystem.Core.Mappings;

/// <summary>
/// Entity -> DTO dönüşümleri. Entity'ler dışarı verilmez, API her zaman DTO döner.
/// </summary>
public static class DtoMappings
{
    public static RouteDto ToDto(this Route route) =>
        new(route.Id, route.Code, route.Name, route.Color, route.IsActive);

    public static RouteDetailDto ToDetailDto(this Route route) =>
        new(route.Id,
            route.Code,
            route.Name,
            route.Color,
            route.IsActive,
            route.CreatedAt,
            route.Directions
                .OrderBy(d => d.Direction)
                .Select(d => new RouteDirectionDto(d.Id, d.Direction, d.Name, d.Stops.Count))
                .ToList());

    public static StopDto ToDto(this Stop stop) =>
        new(stop.Id, stop.Code, stop.Name, stop.Latitude, stop.Longitude);

    public static RouteStopDto ToDto(this RouteStop routeStop) =>
        new(routeStop.SequenceNo,
            routeStop.StopId,
            routeStop.Stop.Code,
            routeStop.Stop.Name,
            routeStop.Stop.Latitude,
            routeStop.Stop.Longitude);

    public static PathPointDto ToDto(this RoutePath point) =>
        new(point.SequenceNo, point.Latitude, point.Longitude);
}
