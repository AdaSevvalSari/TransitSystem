namespace TransitSystem.Core.Simulation;

public class RouteGeometry
{
    private const double EarthRadiusMeters = 6_371_000;

    private readonly GeoPoint[] _points;
    private readonly double[] _cumulative; // başlangıca uzaklık (m)

    public RouteGeometry(IReadOnlyList<GeoPoint> points)
    {
        // Üst üste gelen noktaları atla.
        var unique = new List<GeoPoint>();
        foreach (var point in points)
        {
            if (unique.Count == 0 || Distance(unique[^1], point) > 0)
                unique.Add(point);
        }

        if (unique.Count < 2)
            throw new ArgumentException("Güzergâh en az iki farklı noktadan oluşmalı.", nameof(points));

        _points = unique.ToArray();
        _cumulative = new double[_points.Length];
        for (var i = 1; i < _points.Length; i++)
            _cumulative[i] = _cumulative[i - 1] + Distance(_points[i - 1], _points[i]);
    }

    public double TotalLength => _cumulative[^1];

    public RoutePosition PositionAt(double distance)
    {
        distance = Math.Clamp(distance, 0, TotalLength);

        var i = 1;
        while (i < _points.Length - 1 && _cumulative[i] < distance)
            i++;

        var from = _points[i - 1];
        var to = _points[i];
        var ratio = (distance - _cumulative[i - 1]) / (_cumulative[i] - _cumulative[i - 1]);

        return new RoutePosition(
            from.Latitude + (to.Latitude - from.Latitude) * ratio,
            from.Longitude + (to.Longitude - from.Longitude) * ratio,
            Bearing(from, to));
    }

    // Noktaya en yakın yerin başlangıca uzaklığı (m)
    public double DistanceAt(GeoPoint point)
    {
        var best = 0.0;
        var bestGap = double.MaxValue;

        for (var i = 1; i < _points.Length; i++)
        {
            var t = ProjectOnSegment(_points[i - 1], _points[i], point);
            var from = _points[i - 1];
            var to = _points[i];
            var onSegment = new GeoPoint(
                from.Latitude + (to.Latitude - from.Latitude) * t,
                from.Longitude + (to.Longitude - from.Longitude) * t);

            var gap = Distance(point, onSegment);
            if (gap < bestGap)
            {
                bestGap = gap;
                best = _cumulative[i - 1] + (_cumulative[i] - _cumulative[i - 1]) * t;
            }
        }

        return best;
    }

    // Parçadaki en yakın yerin oranı (0-1)
    private static double ProjectOnSegment(GeoPoint from, GeoPoint to, GeoPoint point)
    {
        var scale = Math.Cos(ToRadians(from.Latitude)); // boylam derecesi kuzeye gidince kısalır
        var dx = (to.Longitude - from.Longitude) * scale;
        var dy = to.Latitude - from.Latitude;
        var px = (point.Longitude - from.Longitude) * scale;
        var py = point.Latitude - from.Latitude;

        return Math.Clamp((px * dx + py * dy) / (dx * dx + dy * dy), 0, 1);
    }

    // Haversine, metre
    public static double Distance(GeoPoint a, GeoPoint b)
    {
        var dLat = ToRadians(b.Latitude - a.Latitude);
        var dLon = ToRadians(b.Longitude - a.Longitude);

        var h = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
              + Math.Cos(ToRadians(a.Latitude)) * Math.Cos(ToRadians(b.Latitude))
              * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        return 2 * EarthRadiusMeters * Math.Asin(Math.Sqrt(h));
    }

    // Kuzey 0, doğu 90
    public static double Bearing(GeoPoint a, GeoPoint b)
    {
        var lat1 = ToRadians(a.Latitude);
        var lat2 = ToRadians(b.Latitude);
        var dLon = ToRadians(b.Longitude - a.Longitude);

        var y = Math.Sin(dLon) * Math.Cos(lat2);
        var x = Math.Cos(lat1) * Math.Sin(lat2) - Math.Sin(lat1) * Math.Cos(lat2) * Math.Cos(dLon);

        return (ToDegrees(Math.Atan2(y, x)) + 360) % 360;
    }

    private static double ToRadians(double degrees) => degrees * Math.PI / 180;

    private static double ToDegrees(double radians) => radians * 180 / Math.PI;
}
