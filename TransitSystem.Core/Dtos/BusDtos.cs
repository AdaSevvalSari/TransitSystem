using TransitSystem.Core.Enums;

namespace TransitSystem.Core.Dtos;

public record BusDto(int Id, string Plate, int RouteId, string RouteCode, Direction Direction, bool IsActive);

public record BusLiveDto(
    int BusId,
    string Plate,
    string RouteCode,
    Direction Direction,
    double Latitude,
    double Longitude,
    double? Heading,
    double? SpeedKmh,
    DateTime RecordedAt);

public record BusPositionDto(
    double Latitude,
    double Longitude,
    double? Heading,
    double? SpeedKmh,
    Direction Direction,
    DateTime RecordedAt);
