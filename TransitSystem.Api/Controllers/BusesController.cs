using Microsoft.AspNetCore.Mvc;
using TransitSystem.Core.Constants;
using TransitSystem.Core.Dtos;
using TransitSystem.Core.Interfaces;

namespace TransitSystem.Api.Controllers;

[ApiController]
[Route("api/buses")]
public class BusesController : ControllerBase
{
    private readonly IBusService _busService;

    public BusesController(IBusService busService)
    {
        _busService = busService;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<BusDto>>> GetAll([FromQuery] int? routeId, CancellationToken cancellationToken) =>
        Ok(await _busService.GetAllAsync(routeId, cancellationToken));

    [HttpGet("live")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<BusLiveDto>>> GetLive([FromQuery] int? routeId, CancellationToken cancellationToken) =>
        Ok(await _busService.GetLiveAsync(routeId, cancellationToken));

    [HttpGet("{id:int}/positions")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<BusPositionDto>>> GetPositions(
        int id, [FromQuery] int minutes = BusHistory.DefaultMinutes, CancellationToken cancellationToken = default) =>
        Ok(await _busService.GetPositionsAsync(id, minutes, cancellationToken));
}
