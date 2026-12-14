using System.Globalization;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Serilog;
using TransitSystem.Api.ErrorHandling;
using TransitSystem.Core.Interfaces;
using TransitSystem.Core.Services;
using TransitSystem.Infrastructure.Data;
using TransitSystem.Infrastructure.Data.Seed;
using TransitSystem.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Loglama: Serilog, ayarları appsettings.json içindeki "Serilog" bölümünden okur.
builder.Services.AddSerilog((services, loggerConfiguration) => loggerConfiguration
    .ReadFrom.Configuration(builder.Configuration)
    .ReadFrom.Services(services)
    .Enrich.FromLogContext()
    .WriteTo.Console());

// Veritabanı: bağlantı dizesi User Secrets'tan gelir (appsettings dosyalarında şifre tutulmaz).
// Tablo ve sütun adları rapordaki gibi snake_case olur (RouteDirection -> route_directions).
builder.Services.AddDbContext<TransitDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
           .UseSnakeCaseNamingConvention());

// Katmanlar: Controller -> Service (Core) -> Repository (Infrastructure) -> DbContext
builder.Services.AddScoped<IRouteRepository, RouteRepository>();
builder.Services.AddScoped<IStopRepository, StopRepository>();
builder.Services.AddScoped<IBusRepository, BusRepository>();
builder.Services.AddScoped<IBusPositionRepository, BusPositionRepository>();
builder.Services.AddScoped<IRouteService, RouteService>();
builder.Services.AddScoped<IStopService, StopService>();
builder.Services.AddScoped<IRouteStopService, RouteStopService>();

builder.Services.AddControllers(options =>
{
    // Zorunlu alan kontrolünü FluentValidation yapar; ASP.NET'in İngilizce "field is required" mesajı tekrar eklenmesin.
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;

    // Adresteki/gövdedeki değer okunamazsa (örn. yön için "abc") dönen mesajlar Türkçe olsun.
    var messages = options.ModelBindingMessageProvider;
    messages.SetAttemptedValueIsInvalidAccessor((value, field) => $"'{value}' değeri {field} için geçersiz.");
    messages.SetNonPropertyAttemptedValueIsInvalidAccessor(value => $"'{value}' değeri geçersiz.");
    messages.SetValueIsInvalidAccessor(value => $"'{value}' değeri geçersiz.");
    messages.SetValueMustNotBeNullAccessor(value => $"'{value}' değeri boş olamaz.");
    messages.SetMissingRequestBodyRequiredValueAccessor(() => "İstek gövdesi boş olamaz.");
});

// Giriş doğrulama (FluentValidation): Validators klasöründeki kurallar her istekte otomatik çalışır.
ValidatorOptions.Global.LanguageManager.Culture = new CultureInfo("tr");
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// Hatalar rapordaki standart formatta (ProblemDetails) döner.
builder.Services.AddProblemDetails(options =>
{
    // Doğrulama hatalarının başlığı Türkçe olsun (varsayılanı "One or more validation errors occurred.").
    options.CustomizeProblemDetails = context =>
    {
        if (context.ProblemDetails is Microsoft.AspNetCore.Mvc.ValidationProblemDetails)
            context.ProblemDetails.Title = "Girilen bilgiler geçersiz";
    };
});
builder.Services.AddExceptionHandler<AppExceptionHandler>();

// Swagger (Swashbuckle)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS (Rapor 2.7): frontend'in API'ye erişebilmesi için
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins("http://localhost:5173", "http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// Health check: /health adresi uygulama ayaktaysa "Healthy" döner
builder.Services.AddHealthChecks();

var app = builder.Build();

// Gün 1 kabul kriteri: PostgreSQL bağlantısını uygulama açılışında doğrula ve sonucu logla.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TransitDbContext>();
    try
    {
        await db.Database.OpenConnectionAsync();
        await db.Database.CloseConnectionAsync();
        app.Logger.LogInformation("PostgreSQL bağlantısı başarılı: {Database}", db.Database.GetDbConnection().Database);

        // Veritabanı boşsa başlangıç verisini (400A hattı) ekle.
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

// Rapor 2.7: app.Build() sonrası, MapControllers'dan önce
app.UseCors("Frontend");

app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
