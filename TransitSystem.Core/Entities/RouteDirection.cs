using TransitSystem.Core.Enums;

namespace TransitSystem.Core.Entities;

// Her hattın bir gidiş, bir dönüş yönü olur.
public class RouteDirection
{
    public int Id { get; set; }
    public int RouteId { get; set; }
    public Direction Direction { get; set; }
    public string Name { get; set; } = null!;

    public Route Route { get; set; } = null!;
    public ICollection<RouteStop> Stops { get; set; } = new List<RouteStop>();
    public ICollection<RoutePath> PathPoints { get; set; } = new List<RoutePath>();
}
