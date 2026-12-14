using TransitSystem.Core.Entities;

namespace TransitSystem.Core.Interfaces;

// Konum kayıtları: simülasyon ekler, API okur.
public interface IBusPositionRepository
{
    void AddRange(IEnumerable<BusPosition> positions);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);

    Task<BusPosition?> GetLatestAsync(int busId, CancellationToken cancellationToken = default);

    // Her aktif otobüsün son konumu, otobüs ve hat bilgisiyle.
    Task<List<BusPosition>> GetLatestForActiveBusesAsync(int? routeId = null, CancellationToken cancellationToken = default);

    Task<List<BusPosition>> GetHistoryAsync(int busId, DateTime since, CancellationToken cancellationToken = default);
}
