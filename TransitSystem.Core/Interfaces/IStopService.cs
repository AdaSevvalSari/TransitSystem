using TransitSystem.Core.Dtos;

namespace TransitSystem.Core.Interfaces;

/// <summary>
/// Durak işlemleri (iş kuralları).
/// </summary>
public interface IStopService
{
    Task<List<StopDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<StopDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<StopDto> CreateAsync(CreateStopRequest request, CancellationToken cancellationToken = default);

    Task<StopDto> UpdateAsync(int id, UpdateStopRequest request, CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
