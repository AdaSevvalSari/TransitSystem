using TransitSystem.Core.Dtos;
using TransitSystem.Core.Entities;
using TransitSystem.Core.Exceptions;
using TransitSystem.Core.Interfaces;
using TransitSystem.Core.Mappings;

namespace TransitSystem.Core.Services;

public class StopService : IStopService
{
    private readonly IStopRepository _stops;

    public StopService(IStopRepository stops)
    {
        _stops = stops;
    }

    public async Task<List<StopDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var stops = await _stops.GetAllAsync(cancellationToken);
        return stops.Select(s => s.ToDto()).ToList();
    }

    public async Task<StopDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var stop = await _stops.GetByIdAsync(id, cancellationToken)
                   ?? throw ServiceErrors.StopNotFound(id);

        return stop.ToDto();
    }

    public async Task<StopDto> CreateAsync(CreateStopRequest request, CancellationToken cancellationToken = default)
    {
        var code = request.Code.Trim();
        await EnsureCodeIsFreeAsync(code, null, cancellationToken);

        var stop = new Stop
        {
            Code = code,
            Name = request.Name.Trim(),
            Latitude = request.Latitude,
            Longitude = request.Longitude
        };

        _stops.Add(stop);
        await _stops.SaveChangesAsync(cancellationToken);

        return stop.ToDto();
    }

    public async Task<StopDto> UpdateAsync(int id, UpdateStopRequest request, CancellationToken cancellationToken = default)
    {
        var stop = await _stops.GetByIdAsync(id, cancellationToken)
                   ?? throw ServiceErrors.StopNotFound(id);

        var code = request.Code.Trim();
        await EnsureCodeIsFreeAsync(code, id, cancellationToken);

        stop.Code = code;
        stop.Name = request.Name.Trim();
        stop.Latitude = request.Latitude;
        stop.Longitude = request.Longitude;

        await _stops.SaveChangesAsync(cancellationToken);

        return stop.ToDto();
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var stop = await _stops.GetByIdAsync(id, cancellationToken)
                   ?? throw ServiceErrors.StopNotFound(id);

        // Hatta kullanılan durak silinemez (veritabanında da route_stops -> stops ilişkisi bunu engeller).
        if (await _stops.IsUsedInRouteAsync(id, cancellationToken))
            throw new ConflictException("stop_in_use", "Durak kullanımda",
                "Bu durak en az bir hattın yönünde kullanılıyor. Silmeden önce hattan çıkarın.");

        _stops.Remove(stop);
        await _stops.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureCodeIsFreeAsync(string code, int? exceptId, CancellationToken cancellationToken)
    {
        if (await _stops.CodeExistsAsync(code, exceptId, cancellationToken))
            throw new ConflictException("stop_code_exists", "Durak kodu kullanılıyor", $"'{code}' kodlu bir durak zaten var.");
    }
}
