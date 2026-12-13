using Microsoft.AspNetCore.Mvc;
using TransitSystem.Core.Dtos;
using TransitSystem.Core.Enums;
using TransitSystem.Core.Interfaces;

namespace TransitSystem.Api.Controllers;

/// <summary>
/// Hattın bir yönündeki sıralı duraklar. direction: 0 = gidiş, 1 = dönüş.
/// </summary>
[ApiController]
[Route("api/routes/{id:int}/directions/{direction}/stops")]
public class RouteStopsController : ControllerBase
{
    private readonly IRouteStopService _routeStopService;

    public RouteStopsController(IRouteStopService routeStopService)
    {
        _routeStopService = routeStopService;
    }

    /// <summary>Yöne ait sıralı duraklar.</summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<RouteStopDto>>> GetStops(int id, Direction direction, CancellationToken cancellationToken) =>
        Ok(await _routeStopService.GetStopsAsync(id, direction, cancellationToken));

    /// <summary>Yöne durak ekle. sequenceNo boşsa sona eklenir; doluysa o sıraya girer, sonrakiler kayar.</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<RouteStopDto>>> AddStop(int id, Direction direction, AddRouteStopRequest request, CancellationToken cancellationToken)
    {
        var stops = await _routeStopService.AddStopAsync(id, direction, request, cancellationToken);
        return CreatedAtAction(nameof(GetStops), new { id, direction = (int)direction }, stops);
    }

    /// <summary>Yönden durak çıkar (durağın kendisi silinmez). Sonraki duraklar bir öne kayar.</summary>
    [HttpDelete("{sequenceNo:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<RouteStopDto>>> RemoveStop(int id, Direction direction, int sequenceNo, CancellationToken cancellationToken) =>
        Ok(await _routeStopService.RemoveStopAsync(id, direction, sequenceNo, cancellationToken));
}
