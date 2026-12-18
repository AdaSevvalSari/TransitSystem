using TransitSystem.Core.Dtos;

namespace TransitSystem.Core.Interfaces;

public interface IBusService
{
    Task<List<BusDto>> GetAllAsync(int? routeId, CancellationToken cancellationToken = default);

    Task<List<BusLiveDto>> GetLiveAsync(int? routeId, CancellationToken cancellationToken = default);

    Task<List<BusPositionDto>> GetPositionsAsync(int id, int minutes, CancellationToken cancellationToken = default);
}
