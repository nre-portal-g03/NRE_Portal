using WebAPI.Data;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddControllers();

// Données : store en mémoire, à remplacer par le DbContext EF Core.
builder.Services.AddSingleton<EnergyStore>();
builder.Services.AddSingleton<InstallationStore>();
builder.Services.AddHttpClient<SwissAddressGeocoder>(client =>
{
    client.BaseAddress = new Uri("https://api3.geo.admin.ch/");
    client.Timeout = TimeSpan.FromSeconds(10);
});

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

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
