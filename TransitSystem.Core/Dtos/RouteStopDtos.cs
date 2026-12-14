namespace TransitSystem.Core.Dtos;

public record RouteStopDto(int SequenceNo, int StopId, string Code, string Name, double Latitude, double Longitude);

// SequenceNo boşsa durak sona eklenir.
public record AddRouteStopRequest(int StopId, int? SequenceNo);
