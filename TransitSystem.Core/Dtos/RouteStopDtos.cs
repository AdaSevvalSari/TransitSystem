namespace TransitSystem.Core.Dtos;

/// <summary>Bir yöndeki durak ve sıra numarası.</summary>
public record RouteStopDto(int SequenceNo, int StopId, string Code, string Name, double Latitude, double Longitude);

/// <summary>
/// Bir yöne durak ekleme. SequenceNo verilmezse durak sona eklenir;
/// verilirse o sıraya girer ve sonraki duraklar bir kayar.
/// </summary>
public record AddRouteStopRequest(int StopId, int? SequenceNo);
