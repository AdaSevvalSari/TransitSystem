namespace TransitSystem.Core.Entities;

/// <summary>
/// Hat (örn. T1 - Merkez - Sanayi).
/// </summary>
public class Route
{
    public int Id { get; set; }
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? Color { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }

    public ICollection<RouteDirection> Directions { get; set; } = new List<RouteDirection>();
}
