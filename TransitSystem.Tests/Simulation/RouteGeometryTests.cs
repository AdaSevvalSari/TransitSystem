using TransitSystem.Core.Simulation;

namespace TransitSystem.Tests.Simulation;

public class RouteGeometryTests
{
    // 1 derece enlem ≈ 111.195 m
    private const double OneDegreeMeters = 111_194.93;

    [Fact]
    public void Distance_same_point_is_zero()
    {
        var p = new GeoPoint(41.0, 28.6);

        Assert.Equal(0, RouteGeometry.Distance(p, p), 6);
    }

    [Fact]
    public void Distance_one_degree_latitude()
    {
        var meters = RouteGeometry.Distance(new GeoPoint(0, 0), new GeoPoint(1, 0));

        Assert.Equal(OneDegreeMeters, meters, 0);
    }

    [Theory]
    [InlineData(1, 0, 0)]    // kuzey
    [InlineData(0, 1, 90)]   // doğu
    [InlineData(-1, 0, 180)] // güney
    [InlineData(0, -1, 270)] // batı
    public void Bearing_main_directions(double lat, double lon, double expected)
    {
        var bearing = RouteGeometry.Bearing(new GeoPoint(0, 0), new GeoPoint(lat, lon));

        Assert.Equal(expected, bearing, 6);
    }

    [Fact]
    public void TotalLength_is_sum_of_segments()
    {
        var geometry = new RouteGeometry([new(0, 0), new(1, 0), new(1, 1)]);

        var expected = RouteGeometry.Distance(new(0, 0), new(1, 0)) + RouteGeometry.Distance(new(1, 0), new(1, 1));
        Assert.Equal(expected, geometry.TotalLength, 6);
    }

    [Fact]
    public void PositionAt_start_and_end()
    {
        var geometry = new RouteGeometry([new(0, 0), new(1, 0), new(1, 1)]);

        var start = geometry.PositionAt(0);
        var end = geometry.PositionAt(geometry.TotalLength);

        Assert.Equal(0, start.Latitude, 6);
        Assert.Equal(0, start.Longitude, 6);
        Assert.Equal(1, end.Latitude, 6);
        Assert.Equal(1, end.Longitude, 6);
    }

    [Fact]
    public void PositionAt_middle_of_segment()
    {
        var geometry = new RouteGeometry([new(0, 0), new(1, 0)]);

        var middle = geometry.PositionAt(geometry.TotalLength / 2);

        Assert.Equal(0.5, middle.Latitude, 6);
        Assert.Equal(0, middle.Longitude, 6);
    }

    [Fact]
    public void PositionAt_second_segment_has_its_heading()
    {
        // Önce kuzey, sonra doğu
        var geometry = new RouteGeometry([new(0, 0), new(1, 0), new(1, 1)]);
        var firstLength = RouteGeometry.Distance(new(0, 0), new(1, 0));

        var onFirst = geometry.PositionAt(firstLength / 2);
        var onSecond = geometry.PositionAt(firstLength + 100);

        Assert.Equal(0, onFirst.Heading, 6);
        Assert.Equal(RouteGeometry.Bearing(new(1, 0), new(1, 1)), onSecond.Heading, 6);
        Assert.Equal(1, onSecond.Latitude, 6);
        Assert.True(onSecond.Longitude > 0);
    }

    [Fact]
    public void PositionAt_outside_route_is_clamped()
    {
        var geometry = new RouteGeometry([new(0, 0), new(1, 0)]);

        var before = geometry.PositionAt(-500);
        var after = geometry.PositionAt(geometry.TotalLength + 500);

        Assert.Equal(0, before.Latitude, 6);
        Assert.Equal(1, after.Latitude, 6);
    }

    [Fact]
    public void Repeated_point_is_skipped()
    {
        var geometry = new RouteGeometry([new(0, 0), new(0, 0), new(1, 0)]);

        var middle = geometry.PositionAt(geometry.TotalLength / 2);

        Assert.Equal(OneDegreeMeters, geometry.TotalLength, 0);
        Assert.Equal(0.5, middle.Latitude, 6);
        Assert.Equal(0, middle.Heading, 6);
    }

    [Fact]
    public void DistanceAt_point_on_route()
    {
        var geometry = new RouteGeometry([new(0, 0), new(0.01, 0), new(0.01, 0.01)]);
        var position = geometry.PositionAt(1500);

        var distance = geometry.DistanceAt(new GeoPoint(position.Latitude, position.Longitude));

        Assert.Equal(1500, distance, 1);
    }

    [Fact]
    public void DistanceAt_point_beside_route()
    {
        // Çizginin ortasının biraz doğusu
        var geometry = new RouteGeometry([new(0, 0), new(0.01, 0)]);

        var distance = geometry.DistanceAt(new GeoPoint(0.005, 0.0002));

        Assert.Equal(geometry.TotalLength / 2, distance, 1);
    }

    [Fact]
    public void DistanceAt_outside_ends_is_clamped()
    {
        var geometry = new RouteGeometry([new(0, 0), new(0.01, 0)]);

        Assert.Equal(0, geometry.DistanceAt(new GeoPoint(-0.01, 0)), 6);
        Assert.Equal(geometry.TotalLength, geometry.DistanceAt(new GeoPoint(0.02, 0)), 6);
    }

    [Fact]
    public void Needs_at_least_two_different_points()
    {
        Assert.Throws<ArgumentException>(() => new RouteGeometry([new(0, 0)]));
        Assert.Throws<ArgumentException>(() => new RouteGeometry([new(0, 0), new(0, 0)]));
    }
}
