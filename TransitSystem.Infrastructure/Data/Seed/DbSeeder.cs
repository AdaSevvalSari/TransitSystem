using Microsoft.EntityFrameworkCore;
using TransitSystem.Core.Entities;
using TransitSystem.Core.Enums;

namespace TransitSystem.Infrastructure.Data.Seed;

/// <summary>
/// Veritabanı boşsa başlangıç verisini ekler: 400A (Haramidere - Beykent) hattı,
/// iki yönün durakları, güzergâh çizgisi ve 2 otobüs. Veri geojson.io'da çizildi.
/// </summary>
public static class DbSeeder
{
    private const string RouteCode = "400A";

    public static async Task SeedAsync(TransitDbContext db, CancellationToken cancellationToken = default)
    {
        await SeedRouteAsync(db, cancellationToken);
        await SeedBusesAsync(db, cancellationToken);
    }

    private static async Task SeedRouteAsync(TransitDbContext db, CancellationToken cancellationToken)
    {
        // Hat zaten varsa bir şey yapma (uygulama her açıldığında çalışır).
        if (await db.Routes.AnyAsync(cancellationToken))
            return;

        var stops = StopData.ToDictionary(
            s => s.Code,
            s => new Stop { Code = s.Code, Name = s.Name, Latitude = s.Lat, Longitude = s.Lon });

        var route = new Route
        {
            Code = RouteCode,
            Name = "Haramidere - Beykent"
        };

        route.Directions.Add(CreateDirection(Direction.Outbound, "Beykent -> Haramidere", OutboundStops, OutboundPath, stops));
        route.Directions.Add(CreateDirection(Direction.Return, "Haramidere -> Beykent", ReturnStops, ReturnPath, stops));

        db.Routes.Add(route);
        await db.SaveChangesAsync(cancellationToken);
    }

    private static async Task SeedBusesAsync(TransitDbContext db, CancellationToken cancellationToken)
    {
        if (await db.Buses.AnyAsync(cancellationToken))
            return;

        var routeId = await db.Routes
            .Where(r => r.Code == RouteCode)
            .Select(r => (int?)r.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (routeId is null)
            return;

        // İkisi de gidişte başlar.
        foreach (var plate in BusPlates)
            db.Buses.Add(new Bus { Plate = plate, RouteId = routeId.Value, Direction = Direction.Outbound });

        await db.SaveChangesAsync(cancellationToken);
    }

    private static readonly string[] BusPlates = ["34 TT 400", "34 TT 401"];

    private static RouteDirection CreateDirection(
        Direction direction,
        string name,
        string[] stopCodes,
        (double Lat, double Lon)[] path,
        Dictionary<string, Stop> stops)
    {
        var routeDirection = new RouteDirection { Direction = direction, Name = name };

        for (var i = 0; i < stopCodes.Length; i++)
            routeDirection.Stops.Add(new RouteStop { Stop = stops[stopCodes[i]], SequenceNo = i + 1 });

        for (var i = 0; i < path.Length; i++)
            routeDirection.PathPoints.Add(new RoutePath { SequenceNo = i + 1, Latitude = path[i].Lat, Longitude = path[i].Lon });

        return routeDirection;
    }

    // Hat verisi docs/hat.geojson dosyasından (geojson.io'da çizilen güzergâh) alındı.

    // (kod, ad, enlem, boylam)
    private static readonly (string Code, string Name, double Lat, double Lon)[] StopData =
    [
        ("S001", "Fabrikalar Caddesi",          41.000569, 28.61831),
        ("S002", "Anadolu Caddesi",             41.003182, 28.626026),
        ("S003", "Osmanlı Caddesi",             41.008067, 28.629163),
        ("S004", "Beylikdüzü Devlet Hastanesi", 41.014776, 28.626199),
        ("S005", "Beykent Metrobüs",            41.018784, 28.632089),
        ("S006", "Cumhuriyet Mahallesi",        41.015187, 28.64152),
        ("S007", "Beylikdüzü Belediye Metrobüs", 41.012524, 28.648578),
        ("S008", "Beylikdüzü",                  41.009457, 28.656887),
        ("S009", "Güzelyurt",                   41.006813, 28.664574),
        ("S010", "Haramidere",                  41.005644, 28.677767),
        ("S011", "Liman Caddesi",               40.996076, 28.678202),
        ("S012", "Yakuplu Mahallesi",           40.990246, 28.672085),
        ("S013", "Kavaklı Caddesi",             40.989777, 28.660714),
        ("S014", "Kavaklı Mahallesi",           40.98627, 28.650259),
        ("S015", "Orhangazi Caddesi",           40.983828, 28.638433),
        ("S016", "Yenievler",                   40.98704, 28.626567),
        ("S017", "Kazım Karabekir Caddesi",     40.991241, 28.616891)
    ];

    // Gidiş (Beykent -> Haramidere): durak kodları, sırasıyla (10 durak)
    private static readonly string[] OutboundStops =
    [
        "S001", "S002", "S003", "S004", "S005", "S006", "S007", "S008", "S009", "S010"
    ];

    // Dönüş (Haramidere -> Beykent): durak kodları, sırasıyla (9 durak)
    private static readonly string[] ReturnStops =
    [
        "S010", "S011", "S012", "S013", "S014", "S015", "S016", "S017", "S001"
    ];

    // Gidiş güzergâh çizgisi (enlem, boylam), sırasıyla (16 nokta)
    private static readonly (double Lat, double Lon)[] OutboundPath =
    [
        (41.000569, 28.61831), (40.999754, 28.621788), (41.00337, 28.62213),
        (41.003179, 28.625743), (41.003256, 28.632189), (41.008076, 28.632065),
        (41.008067, 28.629162), (41.011176, 28.629022), (41.012745, 28.628984),
        (41.014885, 28.62605), (41.02083, 28.62882), (41.019198, 28.631007),
        (41.015881, 28.639682), (41.010165, 28.654829), (41.005919, 28.667172),
        (41.005644, 28.677767)
    ];

    // Dönüş güzergâh çizgisi (enlem, boylam), sırasıyla (17 nokta)
    private static readonly (double Lat, double Lon)[] ReturnPath =
    [
        (41.005644, 28.677767), (41.001547, 28.677069), (40.992191, 28.679007),
        (40.990386, 28.675166), (40.990058, 28.667923), (40.988995, 28.667861),
        (40.989345, 28.665751), (40.989812, 28.6603), (40.989845, 28.653852),
        (40.984903, 28.648885), (40.983666, 28.636858), (40.988752, 28.621347),
        (40.990362, 28.616069), (40.992211, 28.617797), (40.996257, 28.618682),
        (40.999614, 28.617982), (41.000569, 28.61831)
    ];
}
