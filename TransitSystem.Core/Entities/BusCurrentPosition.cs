using TransitSystem.Core.Enums;

namespace TransitSystem.Core.Entities;

// Otobüs başına tek satır, her turda güncellenir.
public class BusCurrentPosition
{
    public int BusId { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double? Heading { get; set; }
    public double? SpeedKmh { get; set; }
    public Direction Direction { get; set; }
    public DateTime RecordedAt { get; set; }

    public Bus Bus { get; set; } = null!;
}
