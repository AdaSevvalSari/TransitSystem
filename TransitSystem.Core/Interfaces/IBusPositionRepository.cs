using TransitSystem.Core.Entities;

namespace TransitSystem.Core.Interfaces;

// Konum kayıtları: simülasyon ekler, API okur.
public interface IBusPositionRepository
{
    // Geçmişe ekler, güncel konumu ve otobüsün yönünü günceller.
    Task SaveStepAsync(IReadOnlyList<BusPosition> positions, CancellationToken cancellationToken = default);

    Task<BusPosition?> GetLatestAsync(int busId, CancellationToken cancellationToken = default);

    // Her aktif otobüsün son konumu, bus_positions'tan.
    Task<List<BusPosition>> GetLatestForActiveBusesAsync(int? routeId = null, CancellationToken cancellationToken = default);

    // Her aktif otobüsün son konumu, bus_current_positions'tan.
    Task<List<BusCurrentPosition>> GetCurrentForActiveBusesAsync(int? routeId = null, CancellationToken cancellationToken = default);

    Task<List<BusPosition>> GetHistoryAsync(int busId, DateTime since, CancellationToken cancellationToken = default);
}
