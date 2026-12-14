namespace TransitSystem.Core.Dtos;

public record StopDto(int Id, string Code, string Name, double Latitude, double Longitude);

public record CreateStopRequest(string Code, string Name, double Latitude, double Longitude);

public record UpdateStopRequest(string Code, string Name, double Latitude, double Longitude);
