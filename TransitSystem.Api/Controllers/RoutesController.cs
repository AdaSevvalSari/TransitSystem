using Microsoft.AspNetCore.Mvc;
using TransitSystem.Core.Dtos;
using TransitSystem.Core.Enums;
using TransitSystem.Core.Interfaces;

namespace TransitSystem.Api.Controllers;

[ApiController]
[Route("api/routes")]
public class RoutesController : ControllerBase
{
    private readonly IRouteService _routeService;

    public RoutesController(IRouteService routeService)
    {
        _routeService = routeService;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<RouteDto>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await _routeService.GetAllAsync(cancellationToken));

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RouteDetailDto>> GetById(int id, CancellationToken cancellationToken) =>
        Ok(await _routeService.GetByIdAsync(id, cancellationToken));

    // Gidiş ve dönüş yönü de oluşturulur.
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RouteDetailDto>> Create(CreateRouteRequest request, CancellationToken cancellationToken)
    {
        var route = await _routeService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = route.Id }, route);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RouteDetailDto>> Update(int id, UpdateRouteRequest request, CancellationToken cancellationToken) =>
        Ok(await _routeService.UpdateAsync(id, request, cancellationToken));

    // Yönleri ve güzergâhı da silinir, duraklar kalır. Otobüsü varsa 409 döner.
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _routeService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }

    // direction: 0 gidiş, 1 dönüş
    [HttpGet("{id:int}/directions/{direction}/path")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<PathPointDto>>> GetPath(int id, Direction direction, CancellationToken cancellationToken) =>
        Ok(await _routeService.GetPathAsync(id, direction, cancellationToken));
}
