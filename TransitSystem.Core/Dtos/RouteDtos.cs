using TransitSystem.Core.Enums;

namespace TransitSystem.Core.Dtos;

public record RouteDto(int Id, string Code, string Name, string? Color, bool IsActive);

public record RouteDetailDto(
    int Id,
    string Code,
    string Name,
    string? Color,
    bool IsActive,
    DateTime CreatedAt,
    IReadOnlyList<RouteDirectionDto> Directions);

public record RouteDirectionDto(int Id, Direction Direction, string Name, int StopCount);

// Gidiş ve dönüş yönü hatla birlikte oluşturulur.
public record CreateRouteRequest(string Code, string Name, string? Color, string OutboundName, string ReturnName);

public record UpdateRouteRequest(string Code, string Name, string? Color, bool IsActive);

public record PathPointDto(int SequenceNo, double Latitude, double Longitude);
