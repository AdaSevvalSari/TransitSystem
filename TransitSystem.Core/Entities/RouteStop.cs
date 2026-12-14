namespace TransitSystem.Core.Entities;

// Yöndeki durak ve sırası.
public class RouteStop
{
    public int Id { get; set; }
    public int RouteDirectionId { get; set; }
    public int StopId { get; set; }
    public int SequenceNo { get; set; }

    public RouteDirection RouteDirection { get; set; } = null!;
    public Stop Stop { get; set; } = null!;
}
