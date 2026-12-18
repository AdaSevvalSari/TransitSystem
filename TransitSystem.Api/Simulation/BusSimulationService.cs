using System.Diagnostics;
using Microsoft.Extensions.Options;
using TransitSystem.Core.Entities;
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

            // Kayıt hatası simülasyonu durdurmaz, bir sonraki turda tekrar dener.
            try
            {
                await SaveAsync(buses, stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Konumlar kaydedilemedi.");
            }
        }
    }

    private async Task SaveAsync(List<SimulatedBus> buses, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var positions = buses.Select(bus =>
        {
            var position = bus.Position;
            return new BusPosition
            {
                BusId = bus.BusId,
                Latitude = position.Latitude,
                Longitude = position.Longitude,
                Heading = position.Heading,
                SpeedKmh = bus.SpeedKmh,
                Direction = bus.Direction,
                RecordedAt = now
            };
        }).ToList();

        using var scope = _scopeFactory.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IBusPositionRepository>();
        await repository.SaveStepAsync(positions, cancellationToken);
    }

    private async Task<List<SimulatedBus>> LoadBusesAsync(CancellationToken cancellationToken)
    {
        // DbContext scoped, kendi scope'umuzu açıyoruz.
        using var scope = _scopeFactory.CreateScope();
        var busRepository = scope.ServiceProvider.GetRequiredService<IBusRepository>();
        var routeRepository = scope.ServiceProvider.GetRequiredService<IRouteRepository>();
        var positionRepository = scope.ServiceProvider.GetRequiredService<IBusPositionRepository>();

        var lastPositions = (await positionRepository.GetLatestForActiveBusesAsync(cancellationToken: cancellationToken))
            .ToDictionary(p => p.BusId);
        var result = new List<SimulatedBus>();

        foreach (var routeBuses in (await busRepository.GetActiveAsync(cancellationToken)).GroupBy(b => b.RouteId))
        {
            var paths = await LoadPathsAsync(routeRepository, routeBuses.Key, cancellationToken);
            if (paths is null)
            {
                _logger.LogWarning("{RouteId} numaralı hattın güzergâhı eksik, otobüsleri atlandı.", routeBuses.Key);
                continue;
            }

            var list = routeBuses.ToList();
            for (var i = 0; i < list.Count; i++)
            {
                var bus = list[i];
                SimulatedBus simulated;

                if (lastPositions.TryGetValue(bus.Id, out var last))
                {
                    // Kaldığı yerden devam
                    var distance = paths[last.Direction].DistanceAt(new GeoPoint(last.Latitude, last.Longitude));
                    simulated = new SimulatedBus(bus.Id, bus.Plate, last.Direction, distance, paths);
                }
                else
                {
                    // İlk açılış: biri başta, biri ortada
                    var start = paths[bus.Direction].TotalLength * i / list.Count;
                    simulated = new SimulatedBus(bus.Id, bus.Plate, bus.Direction, start, paths);
                }

                result.Add(simulated);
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
