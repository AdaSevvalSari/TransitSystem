namespace TransitSystem.Core.Entities;

// Güzergâh çizgisinin bir noktası.
public class RoutePath
{
    public long Id { get; set; }
    public int RouteDirectionId { get; set; }
    public int SequenceNo { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public RouteDirection RouteDirection { get; set; } = null!;
}
