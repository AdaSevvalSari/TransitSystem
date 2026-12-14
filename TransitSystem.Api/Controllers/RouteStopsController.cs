using Microsoft.AspNetCore.Mvc;
using TransitSystem.Core.Dtos;
using TransitSystem.Core.Enums;
using TransitSystem.Core.Interfaces;

namespace TransitSystem.Api.Controllers;

// direction: 0 gidiş, 1 dönüş
[ApiController]
[Route("api/routes/{id:int}/directions/{direction}/stops")]
public class RouteStopsController : ControllerBase
{
    private readonly IRouteStopService _routeStopService;

    public RouteStopsController(IRouteStopService routeStopService)
    {
        _routeStopService = routeStopService;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<RouteStopDto>>> GetStops(int id, Direction direction, CancellationToken cancellationToken) =>
        Ok(await _routeStopService.GetStopsAsync(id, direction, cancellationToken));

    // sequenceNo boşsa sona eklenir, doluysa araya girer.
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<RouteStopDto>>> AddStop(int id, Direction direction, AddRouteStopRequest request, CancellationToken cancellationToken)
    {
        var stops = await _routeStopService.AddStopAsync(id, direction, request, cancellationToken);
        return CreatedAtAction(nameof(GetStops), new { id, direction = (int)direction }, stops);
    }

    // Durak hattan çıkar, kendisi silinmez.
    [HttpDelete("{sequenceNo:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<RouteStopDto>>> RemoveStop(int id, Direction direction, int sequenceNo, CancellationToken cancellationToken) =>
        Ok(await _routeStopService.RemoveStopAsync(id, direction, sequenceNo, cancellationToken));
}
