using TransitSystem.Core.Enums;

namespace TransitSystem.Core.Entities;

/// <summary>
/// Hattın bir yönü (gidiş veya dönüş). Her hattın en fazla bir gidiş ve bir dönüş yönü olur.
/// </summary>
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
