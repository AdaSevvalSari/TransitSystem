namespace TransitSystem.Core.Entities;

public class Route
{
    public const string DefaultColor = "#1976d2";

    public int Id { get; set; }
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? Color { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }

    public ICollection<RouteDirection> Directions { get; set; } = new List<RouteDirection>();
}
