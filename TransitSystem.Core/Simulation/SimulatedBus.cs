using TransitSystem.Core.Enums;

namespace TransitSystem.Core.Simulation;

public class SimulatedBus
{
    private readonly IReadOnlyDictionary<Direction, RouteGeometry> _paths;

    public SimulatedBus(int busId, string plate, Direction direction, double distanceMeters,
        IReadOnlyDictionary<Direction, RouteGeometry> paths)
    {
        if (!paths.ContainsKey(Direction.Outbound) || !paths.ContainsKey(Direction.Return))
            throw new ArgumentException("Gidiş ve dönüş güzergâhı gerekli.", nameof(paths));

        BusId = busId;
        Plate = plate;
        Direction = direction;
        DistanceMeters = distanceMeters;
        _paths = paths;
    }

    public int BusId { get; }
    public string Plate { get; }
    public Direction Direction { get; private set; }
    public double DistanceMeters { get; private set; }
    public double SpeedKmh { get; private set; }

    public RoutePosition Position => _paths[Direction].PositionAt(DistanceMeters);

    public void Move(double speedKmh, double seconds)
    {
        SpeedKmh = speedKmh;
        DistanceMeters += speedKmh / 3.6 * seconds; // km/s -> m/sn

        // Hat sonunda diğer yöne geç.
        while (DistanceMeters >= _paths[Direction].TotalLength)
        {
            DistanceMeters -= _paths[Direction].TotalLength;
            Direction = Direction == Direction.Outbound ? Direction.Return : Direction.Outbound;
        }
    }
}
