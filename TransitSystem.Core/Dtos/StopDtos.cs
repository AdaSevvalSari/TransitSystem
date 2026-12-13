namespace TransitSystem.Core.Dtos;

/// <summary>Durak bilgisi.</summary>
public record StopDto(int Id, string Code, string Name, double Latitude, double Longitude);

/// <summary>Yeni durak.</summary>
public record CreateStopRequest(string Code, string Name, double Latitude, double Longitude);

/// <summary>Durak güncelleme.</summary>
public record UpdateStopRequest(string Code, string Name, double Latitude, double Longitude);
