using TransitSystem.Core.Enums;

namespace TransitSystem.Core.Entities;

public class BusPosition
{
    public long Id { get; set; }
    public int BusId { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double? Heading { get; set; } // 0-360 derece, ikonun yönü
    public double? SpeedKmh { get; set; }
    public Direction Direction { get; set; }
    public DateTime RecordedAt { get; set; }

    public Bus Bus { get; set; } = null!;
}
