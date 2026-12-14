namespace TransitSystem.Core.Entities;

// Aynı durak birden fazla hatta olabilir.
public class Stop
{
    public int Id { get; set; }
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<RouteStop> RouteStops { get; set; } = new List<RouteStop>();
}
