using TransitSystem.Core.Enums;

namespace TransitSystem.Core.Entities;

public class Bus
{
    public int Id { get; set; }
    public string Plate { get; set; } = null!;
    public int RouteId { get; set; }
    public Direction Direction { get; set; } // şu an gittiği yön
    public bool IsActive { get; set; } = true;

    public Route Route { get; set; } = null!;
    public ICollection<BusPosition> Positions { get; set; } = new List<BusPosition>();
}
