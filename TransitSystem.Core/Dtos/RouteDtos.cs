using TransitSystem.Core.Enums;

namespace TransitSystem.Core.Dtos;

/// <summary>Hat listesinde dönen özet bilgi.</summary>
public record RouteDto(int Id, string Code, string Name, string? Color, bool IsActive);

/// <summary>Hat detayı, yönleriyle birlikte.</summary>
public record RouteDetailDto(
    int Id,
    string Code,
    string Name,
    string? Color,
    bool IsActive,
    DateTime CreatedAt,
    IReadOnlyList<RouteDirectionDto> Directions);

/// <summary>Hattın bir yönü (0 = gidiş, 1 = dönüş) ve o yöndeki durak sayısı.</summary>
public record RouteDirectionDto(int Id, Direction Direction, string Name, int StopCount);

/// <summary>Yeni hat. Gidiş ve dönüş yönleri hatla birlikte oluşturulur.</summary>
public record CreateRouteRequest(string Code, string Name, string? Color, string OutboundName, string ReturnName);

/// <summary>Hat güncelleme.</summary>
public record UpdateRouteRequest(string Code, string Name, string? Color, bool IsActive);

/// <summary>Güzergâh çizgisinin bir noktası (haritada polyline için).</summary>
public record PathPointDto(int SequenceNo, double Latitude, double Longitude);
