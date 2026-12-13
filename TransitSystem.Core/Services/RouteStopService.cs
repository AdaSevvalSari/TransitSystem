using TransitSystem.Core.Dtos;
using TransitSystem.Core.Entities;
using TransitSystem.Core.Enums;
using TransitSystem.Core.Exceptions;
using TransitSystem.Core.Interfaces;
using TransitSystem.Core.Mappings;

namespace TransitSystem.Core.Services;

/// <summary>
/// Hattın bir yönündeki durakların sırası. Sıra numaraları her zaman 1, 2, 3... şeklinde boşluksuz tutulur.
/// </summary>
public class RouteStopService : IRouteStopService
{
    private readonly IRouteRepository _routes;
    private readonly IStopRepository _stops;

    public RouteStopService(IRouteRepository routes, IStopRepository stops)
    {
        _routes = routes;
        _stops = stops;
    }

    public async Task<List<RouteStopDto>> GetStopsAsync(int routeId, Direction direction, CancellationToken cancellationToken = default)
    {
        var routeDirection = await GetDirectionAsync(routeId, direction, cancellationToken);

        return routeDirection.Stops
            .OrderBy(s => s.SequenceNo)
            .Select(s => s.ToDto())
            .ToList();
    }

    public async Task<List<RouteStopDto>> AddStopAsync(int routeId, Direction direction, AddRouteStopRequest request, CancellationToken cancellationToken = default)
    {
        var routeDirection = await GetDirectionAsync(routeId, direction, cancellationToken);

        var stop = await _stops.GetByIdAsync(request.StopId, cancellationToken)
                   ?? throw ServiceErrors.StopNotFound(request.StopId);

        var ordered = routeDirection.Stops.OrderBy(s => s.SequenceNo).ToList();

        // Sıra verilmezse sona eklenir; verilirse o sıraya girer, sonrakiler bir kayar.
        var position = request.SequenceNo ?? ordered.Count + 1;
        if (position < 1 || position > ordered.Count + 1)
            throw new BadRequestException("invalid_sequence_no", "Geçersiz sıra numarası",
                $"Sıra numarası 1 ile {ordered.Count + 1} arasında olmalı.");

        ordered.Insert(position - 1, new RouteStop { RouteDirectionId = routeDirection.Id, StopId = stop.Id, Stop = stop });

        await _routes.SaveStopOrderAsync(routeDirection, ordered, cancellationToken);

        return ordered.Select(s => s.ToDto()).ToList();
    }

    public async Task<List<RouteStopDto>> RemoveStopAsync(int routeId, Direction direction, int sequenceNo, CancellationToken cancellationToken = default)
    {
        var routeDirection = await GetDirectionAsync(routeId, direction, cancellationToken);

        var target = routeDirection.Stops.FirstOrDefault(s => s.SequenceNo == sequenceNo)
                     ?? throw new NotFoundException("route_stop_not_found", "Durak bulunamadı",
                         $"Bu yönde {sequenceNo} sıra numaralı durak yok.");

        // Çıkarılan durağın yerindeki boşluk kapanır (sonrakiler bir öne kayar).
        var ordered = routeDirection.Stops
            .Where(s => s != target)
            .OrderBy(s => s.SequenceNo)
            .ToList();

        await _routes.SaveStopOrderAsync(routeDirection, ordered, cancellationToken);

        return ordered.Select(s => s.ToDto()).ToList();
    }

    private async Task<RouteDirection> GetDirectionAsync(int routeId, Direction direction, CancellationToken cancellationToken)
    {
        ServiceErrors.EnsureValidDirection(direction);

        var routeDirection = await _routes.GetDirectionWithStopsAsync(routeId, direction, cancellationToken);
        if (routeDirection is not null)
            return routeDirection;

        if (await _routes.GetByIdAsync(routeId, cancellationToken) is null)
            throw ServiceErrors.RouteNotFound(routeId);

        throw ServiceErrors.DirectionNotFound(routeId, direction);
    }
}
