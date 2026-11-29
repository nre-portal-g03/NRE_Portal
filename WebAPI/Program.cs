using Microsoft.EntityFrameworkCore;
using WebAPI.Data;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddControllers();

var connectionString = builder.Configuration.GetConnectionString("NreDatabase")
    ?? throw new InvalidOperationException("Configurez ConnectionStrings:NreDatabase dans les secrets utilisateur de WebAPI ou une variable d'environnement.");
builder.Services.AddDbContext<NreDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddScoped<EnergyStore>();
builder.Services.AddScoped<IAnnualEnergySummaryStore, AnnualEnergySummaryStore>();
builder.Services.AddScoped<IEnergyComparisonStore, EnergyComparisonStore>();
builder.Services.AddScoped<InstallationStore>();
builder.Services.AddHttpClient<SwissAddressGeocoder>(client =>
{
    client.BaseAddress = new Uri("https://api3.geo.admin.ch/");
    client.Timeout = TimeSpan.FromSeconds(10);
});
builder.Services.AddMemoryCache();
builder.Services.AddHttpClient<FederalInstallationSource>(client =>
{
    client.BaseAddress = new Uri("https://data.geo.admin.ch/");
    client.Timeout = TimeSpan.FromSeconds(60);
});
builder.Services.AddHttpClient<SwissgridProductionSource>(client =>
{
    client.BaseAddress = new Uri("https://www.bfe-ogd.ch/");
    client.Timeout = TimeSpan.FromSeconds(60);
});

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (args is ["--import-installations", var importPath])
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<NreDbContext>();
    var result = await LegacyInstallationImporter.ImportAsync(db, importPath);
    Console.WriteLine($"Installations importées : {result.Imported}; déjà présentes : {result.AlreadyPresent}.");
    return;
}

// Swagger
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "WebAPI v1");
    c.RoutePrefix = "swagger";
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
