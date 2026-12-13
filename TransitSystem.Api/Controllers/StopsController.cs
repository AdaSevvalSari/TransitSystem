using Microsoft.AspNetCore.Mvc;
using TransitSystem.Core.Dtos;
using TransitSystem.Core.Interfaces;

namespace TransitSystem.Api.Controllers;

[ApiController]
[Route("api/stops")]
public class StopsController : ControllerBase
{
    private readonly IStopService _stopService;

    public StopsController(IStopService stopService)
    {
        _stopService = stopService;
    }

    /// <summary>Tüm duraklar.</summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<StopDto>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await _stopService.GetAllAsync(cancellationToken));

    /// <summary>Durak detayı.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StopDto>> GetById(int id, CancellationToken cancellationToken) =>
        Ok(await _stopService.GetByIdAsync(id, cancellationToken));

    /// <summary>Durak ekle.</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<StopDto>> Create(CreateStopRequest request, CancellationToken cancellationToken)
    {
        var stop = await _stopService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = stop.Id }, stop);
    }

    /// <summary>Durak güncelle.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<StopDto>> Update(int id, UpdateStopRequest request, CancellationToken cancellationToken) =>
        Ok(await _stopService.UpdateAsync(id, request, cancellationToken));

    /// <summary>Durak sil (bir hatta kullanılıyorsa silinmez, 409 döner).</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _stopService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
