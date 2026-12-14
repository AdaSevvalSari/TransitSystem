namespace TransitSystem.Core.Simulation;

public class SimulationOptions
{
    public const string SectionName = "Simulation";

    public int IntervalSeconds { get; set; } = 3;
    public double MinSpeedKmh { get; set; } = 20;
    public double MaxSpeedKmh { get; set; } = 40;
}
