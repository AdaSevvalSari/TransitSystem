using TransitSystem.Core.Dtos;
using TransitSystem.Core.Exceptions;
using TransitSystem.Core.Interfaces;
using TransitSystem.Core.Mappings;

namespace TransitSystem.Core.Services;

public class BusService : IBusService
{
    // En yavaş hızda bir tam tur ~51 dk
    public const int MaxHistoryMinutes = 60;

    private readonly IBusRepository _buses;
    private readonly IBusPositionRepository _positions;

    public BusService(IBusRepository buses, IBusPositionRepository positions)
    {
        _buses = buses;
        _positions = positions;
    }

    public async Task<List<BusDto>> GetAllAsync(int? routeId, CancellationToken cancellationToken = default)
    {
        var buses = await _buses.GetAllAsync(routeId, cancellationToken);
        return buses.Select(b => b.ToDto()).ToList();
    }

    public async Task<List<BusLiveDto>> GetLiveAsync(int? routeId, CancellationToken cancellationToken = default)
    {
        var current = await _positions.GetCurrentForActiveBusesAsync(routeId, cancellationToken);
        return current.Select(c => c.ToLiveDto()).ToList();
    }

    public async Task<List<BusPositionDto>> GetPositionsAsync(int id, int minutes, CancellationToken cancellationToken = default)
    {
        if (minutes < 1 || minutes > MaxHistoryMinutes)
            throw new BadRequestException("invalid_minutes", "Geçersiz süre",
                $"Dakika 1 ile {MaxHistoryMinutes} arasında olmalı.");

        _ = await _buses.GetByIdAsync(id, cancellationToken) ?? throw ServiceErrors.BusNotFound(id);

        var since = DateTime.UtcNow.AddMinutes(-minutes);
        var positions = await _positions.GetHistoryAsync(id, since, cancellationToken);
        return positions.Select(p => p.ToDto()).ToList();
    }
}
