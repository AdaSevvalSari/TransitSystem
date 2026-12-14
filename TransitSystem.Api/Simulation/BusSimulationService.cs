using System.Diagnostics;
using Microsoft.Extensions.Options;
using TransitSystem.Core.Enums;
using TransitSystem.Core.Interfaces;
using TransitSystem.Core.Simulation;

namespace TransitSystem.Api.Simulation;

public class BusSimulationService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly SimulationOptions _options;
    private readonly ILogger<BusSimulationService> _logger;

    public BusSimulationService(IServiceScopeFactory scopeFactory, IOptions<SimulationOptions> options,
        ILogger<BusSimulationService> logger)
    {
        _scopeFactory = scopeFactory;
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        List<SimulatedBus> buses;
        try
        {
            buses = await LoadBusesAsync(stoppingToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Simülasyon başlatılamadı.");
            return;
        }

        if (buses.Count == 0)
        {
            _logger.LogWarning("Simülasyon için aktif otobüs yok.");
            return;
        }

        foreach (var bus in buses)
            Log(bus);

        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(_options.IntervalSeconds));
        var clock = Stopwatch.StartNew();

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            // Geçen gerçek süre
            var seconds = clock.Elapsed.TotalSeconds;
            clock.Restart();

            foreach (var bus in buses)
            {
                bus.Move(RandomSpeed(), seconds);
                Log(bus);
            }
        }
    }

    private async Task<List<SimulatedBus>> LoadBusesAsync(CancellationToken cancellationToken)
    {
        // DbContext scoped, kendi scope'umuzu açıyoruz.
        using var scope = _scopeFactory.CreateScope();
        var busRepository = scope.ServiceProvider.GetRequiredService<IBusRepository>();
        var routeRepository = scope.ServiceProvider.GetRequiredService<IRouteRepository>();

        var result = new List<SimulatedBus>();

        foreach (var routeBuses in (await busRepository.GetActiveAsync(cancellationToken)).GroupBy(b => b.RouteId))
        {
            var paths = await LoadPathsAsync(routeRepository, routeBuses.Key, cancellationToken);
            if (paths is null)
            {
                _logger.LogWarning("{RouteId} numaralı hattın güzergâhı eksik, otobüsleri atlandı.", routeBuses.Key);
                continue;
            }

            // Biri başta, biri ortada başlar.
            var list = routeBuses.ToList();
            for (var i = 0; i < list.Count; i++)
            {
                var start = paths[list[i].Direction].TotalLength * i / list.Count;
                result.Add(new SimulatedBus(list[i].Id, list[i].Plate, list[i].Direction, start, paths));
            }
        }

        return result;
    }

    private static async Task<Dictionary<Direction, RouteGeometry>?> LoadPathsAsync(
        IRouteRepository routes, int routeId, CancellationToken cancellationToken)
    {
        var paths = new Dictionary<Direction, RouteGeometry>();

        foreach (var direction in Enum.GetValues<Direction>())
        {
            var points = await routes.GetPathAsync(routeId, direction, cancellationToken);
            if (points is null || points.Count < 2)
                return null;

            paths[direction] = new RouteGeometry(points.Select(p => new GeoPoint(p.Latitude, p.Longitude)).ToList());
        }

        return paths;
    }

    private double RandomSpeed() =>
        _options.MinSpeedKmh + Random.Shared.NextDouble() * (_options.MaxSpeedKmh - _options.MinSpeedKmh);

    private void Log(SimulatedBus bus)
    {
        var position = bus.Position;
        _logger.LogInformation(
            "{Plate} | {Direction} | {Distance:F0} m | {Latitude:F5}, {Longitude:F5} | {Heading:F0}° | {Speed:F1} km/s",
            bus.Plate, bus.Direction == Direction.Outbound ? "gidiş" : "dönüş", bus.DistanceMeters,
            position.Latitude, position.Longitude, position.Heading, bus.SpeedKmh);
    }
}
