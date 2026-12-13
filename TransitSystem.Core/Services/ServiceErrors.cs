using TransitSystem.Core.Enums;
using TransitSystem.Core.Exceptions;

namespace TransitSystem.Core.Services;

/// <summary>
/// Servislerde tekrar eden hata mesajları tek yerde.
/// </summary>
internal static class ServiceErrors
{
    public static NotFoundException RouteNotFound(int id) =>
        new("route_not_found", "Hat bulunamadı", $"{id} numaralı hat yok.");

    public static NotFoundException DirectionNotFound(int routeId, Direction direction) =>
        new("direction_not_found", "Yön bulunamadı", $"{routeId} numaralı hattın {DirectionText(direction)} yönü yok.");

    public static NotFoundException StopNotFound(int id) =>
        new("stop_not_found", "Durak bulunamadı", $"{id} numaralı durak yok.");

    /// <summary>Adreste 0 (gidiş) veya 1 (dönüş) dışında bir yön gelirse hata verir.</summary>
    public static void EnsureValidDirection(Direction direction)
    {
        if (!Enum.IsDefined(direction))
            throw new BadRequestException("invalid_direction", "Geçersiz yön", "Yön 0 (gidiş) veya 1 (dönüş) olmalı.");
    }

    public static string DirectionText(Direction direction) =>
        direction == Direction.Outbound ? "gidiş" : "dönüş";
}
