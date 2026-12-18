using System.Globalization;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Serilog;
using TransitSystem.Api.ErrorHandling;
using TransitSystem.Api.Simulation;
using TransitSystem.Core.Interfaces;
using TransitSystem.Core.Services;
using TransitSystem.Core.Simulation;
using TransitSystem.Infrastructure.Data;
using TransitSystem.Infrastructure.Data.Seed;
using TransitSystem.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Serilog ayarları appsettings.json'da.
builder.Services.AddSerilog((services, loggerConfiguration) => loggerConfiguration
    .ReadFrom.Configuration(builder.Configuration)
    .ReadFrom.Services(services)
    .Enrich.FromLogContext()
    .WriteTo.Console());

// Bağlantı dizesi User Secrets'ta, tablo adları snake_case.
builder.Services.AddDbContext<TransitDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
           .UseSnakeCaseNamingConvention());

// Controller -> Service -> Repository -> DbContext
builder.Services.AddScoped<IRouteRepository, RouteRepository>();
builder.Services.AddScoped<IStopRepository, StopRepository>();
builder.Services.AddScoped<IBusRepository, BusRepository>();
builder.Services.AddScoped<IBusPositionRepository, BusPositionRepository>();
builder.Services.AddScoped<IRouteService, RouteService>();
builder.Services.AddScoped<IStopService, StopService>();
builder.Services.AddScoped<IRouteStopService, RouteStopService>();
builder.Services.AddScoped<IBusService, BusService>();

builder.Services.AddControllers(options =>
{
    // Zorunlu alan kontrolü FluentValidation'da.
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;

    // Okunamayan değerler için Türkçe mesajlar.
    var messages = options.ModelBindingMessageProvider;
    messages.SetAttemptedValueIsInvalidAccessor((value, field) => $"'{value}' değeri {field} için geçersiz.");
    messages.SetNonPropertyAttemptedValueIsInvalidAccessor(value => $"'{value}' değeri geçersiz.");
    messages.SetValueIsInvalidAccessor(value => $"'{value}' değeri geçersiz.");
    messages.SetValueMustNotBeNullAccessor(value => $"'{value}' değeri boş olamaz.");
    messages.SetMissingRequestBodyRequiredValueAccessor(() => "İstek gövdesi boş olamaz.");
});

// Validators klasöründeki kurallar otomatik çalışır.
ValidatorOptions.Global.LanguageManager.Culture = new CultureInfo("tr");
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// Hatalar ProblemDetails formatında döner.
builder.Services.AddProblemDetails(options =>
{
    // Doğrulama hatası başlığı Türkçe.
    options.CustomizeProblemDetails = context =>
    {
        if (context.ProblemDetails is Microsoft.AspNetCore.Mvc.ValidationProblemDetails)
            context.ProblemDetails.Title = "Girilen bilgiler geçersiz";
    };
});
builder.Services.AddExceptionHandler<AppExceptionHandler>();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS: izinli adresler appsettings.json'da
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins(builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? [])
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// Otobüs simülasyonu
builder.Services.AddOptions<SimulationOptions>()
    .Bind(builder.Configuration.GetSection(SimulationOptions.SectionName))
    .Validate(o => o.IntervalSeconds > 0 && o.MinSpeedKmh > 0 && o.MinSpeedKmh <= o.MaxSpeedKmh,
        "Simulation ayarları geçersiz.")
    .ValidateOnStart();
builder.Services.AddHostedService<BusSimulationService>();

// /health: uygulama ayaktaysa "Healthy"
builder.Services.AddHealthChecks();

var app = builder.Build();

// Açılışta veritabanı bağlantısını kontrol et.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TransitDbContext>();
    try
    {
        await db.Database.OpenConnectionAsync();
        await db.Database.CloseConnectionAsync();
        app.Logger.LogInformation("PostgreSQL bağlantısı başarılı: {Database}", db.Database.GetDbConnection().Database);

        // Veritabanı boşsa seed verisini ekle.
        await DbSeeder.SeedAsync(db);
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "PostgreSQL bağlantısı kurulamadı.");
    }
}

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// CORS, MapControllers'dan önce gelmeli.
app.UseCors("Frontend");

app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
