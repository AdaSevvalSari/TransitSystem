using TransitSystem.Core.Enums;
using TransitSystem.Core.Simulation;

namespace TransitSystem.Tests.Simulation;

public class SimulatedBusTests
{
    // Gidiş kuzeye, dönüş güneye
    private static readonly Dictionary<Direction, RouteGeometry> Paths = new()
    {
        [Direction.Outbound] = new RouteGeometry([new(0, 0), new(0.01, 0)]),
        [Direction.Return] = new RouteGeometry([new(0.01, 0), new(0, 0)])
    };

    private static double Length => Paths[Direction.Outbound].TotalLength;

    [Fact]
    public void Move_adds_speed_times_time()
    {
        var bus = new SimulatedBus(1, "34 TT 400", Direction.Outbound, 0, Paths);

        bus.Move(36, 10); // 10 m/sn, 100 m

        Assert.Equal(100, bus.DistanceMeters, 6);
        Assert.Equal(36, bus.SpeedKmh);
        Assert.Equal(Direction.Outbound, bus.Direction);
    }

    [Fact]
    public void Position_follows_current_direction()
    {
        var bus = new SimulatedBus(1, "34 TT 400", Direction.Outbound, Length / 2, Paths);

        var position = bus.Position;

        Assert.Equal(0.005, position.Latitude, 6);
        Assert.Equal(0, position.Heading, 6);
    }

    [Fact]
    public void Passing_the_end_switches_direction_and_keeps_extra_distance()
    {
        var bus = new SimulatedBus(1, "34 TT 400", Direction.Outbound, Length - 50, Paths);

        bus.Move(36, 10); // 100 m

        Assert.Equal(Direction.Return, bus.Direction);
        Assert.Equal(50, bus.DistanceMeters, 6);
        Assert.Equal(180, bus.Position.Heading, 6);
    }

    [Fact]
    public void Return_end_switches_back_to_outbound()
    {
        var bus = new SimulatedBus(1, "34 TT 400", Direction.Return, Length - 10, Paths);

        bus.Move(36, 2); // 20 m

        Assert.Equal(Direction.Outbound, bus.Direction);
        Assert.Equal(10, bus.DistanceMeters, 6);
    }

    [Fact]
    public void Missing_direction_path_is_rejected()
    {
        var onlyOutbound = new Dictionary<Direction, RouteGeometry> { [Direction.Outbound] = Paths[Direction.Outbound] };

        Assert.Throws<ArgumentException>(() => new SimulatedBus(1, "34 TT 400", Direction.Outbound, 0, onlyOutbound));
    }
}
