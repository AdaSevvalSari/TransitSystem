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

    /// <summary>Tüm hatlar.</summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<RouteDto>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await _routeService.GetAllAsync(cancellationToken));

    /// <summary>Hat detayı (yönler dahil).</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RouteDetailDto>> GetById(int id, CancellationToken cancellationToken) =>
        Ok(await _routeService.GetByIdAsync(id, cancellationToken));

    /// <summary>Hat oluştur (gidiş ve dönüş yönleriyle birlikte).</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RouteDetailDto>> Create(CreateRouteRequest request, CancellationToken cancellationToken)
    {
        var route = await _routeService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = route.Id }, route);
    }

    /// <summary>Hat güncelle.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RouteDetailDto>> Update(int id, UpdateRouteRequest request, CancellationToken cancellationToken) =>
        Ok(await _routeService.UpdateAsync(id, request, cancellationToken));

    /// <summary>Hat sil (yönleri, durak sıraları ve güzergâhı da silinir; duraklar kalır).</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _routeService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }

    /// <summary>Güzergâh polyline noktaları. direction: 0 = gidiş, 1 = dönüş.</summary>
    [HttpGet("{id:int}/directions/{direction}/path")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<PathPointDto>>> GetPath(int id, Direction direction, CancellationToken cancellationToken) =>
        Ok(await _routeService.GetPathAsync(id, direction, cancellationToken));
}
