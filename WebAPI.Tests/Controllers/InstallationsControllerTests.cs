using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using Moq.Protected;
using WebAPI.Controllers;
using WebAPI.Data;
using WebAPI.Models;

namespace WebAPI.Tests.Controllers;

/// <summary>Vérifie le contrôleur des installations privées.</summary>
public sealed class InstallationsControllerTests
{
    [Fact]
    public async Task GetAll_ReturnsOkWithInstallations()
    {
        await using var db = CreateDbContext();
        var energy = await db.EnergyTypes.SingleAsync(item => item.Id == "pv");
        db.Installations.Add(CreateInstallation(energy.Id));
        await db.SaveChangesAsync();
        var controller = CreateController(db);

        var result = await controller.GetAll(CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var installations = Assert.IsAssignableFrom<IEnumerable<Installation>>(ok.Value);
        Assert.Single(installations);
    }

    [Fact]
    public async Task Create_WhenEnergyDoesNotExist_ReturnsValidationProblemWithoutGeocoding()
    {
        await using var db = CreateDbContext();
        var handler = CreateHandler();
        var controller = CreateController(db, handler);

        var result = await controller.Create(CreateInput("unknown"), CancellationToken.None);

        var problem = Assert.IsType<ObjectResult>(result.Result);
        var details = Assert.IsType<ValidationProblemDetails>(problem.Value);
        Assert.Contains(nameof(InstallationInput.EnergyTypeId), details.Errors.Keys);
        handler.Protected().Verify("SendAsync", Times.Never(), ItExpr.IsAny<HttpRequestMessage>(),
            ItExpr.IsAny<CancellationToken>());
    }

    [Fact]
    public async Task Create_WhenAddressIsNotFound_ReturnsValidationProblem()
    {
        await using var db = CreateDbContext();
        var handler = CreateHandler(HttpStatusCode.OK, new { results = Array.Empty<object>() });
        var controller = CreateController(db, handler);

        var result = await controller.Create(CreateInput("pv"), CancellationToken.None);

        var problem = Assert.IsType<ObjectResult>(result.Result);
        var details = Assert.IsType<ValidationProblemDetails>(problem.Value);
        Assert.Contains(nameof(InstallationInput.Street), details.Errors.Keys);
    }

    [Fact]
    public async Task Create_WhenGeocoderIsUnavailable_ReturnsServiceUnavailable()
    {
        await using var db = CreateDbContext();
        var handler = CreateHandler(new HttpRequestException());
        var controller = CreateController(db, handler);

        var result = await controller.Create(CreateInput("pv"), CancellationToken.None);

        var problem = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status503ServiceUnavailable, problem.StatusCode);
    }

    [Fact]
    public async Task Create_WhenGeocoderTimesOut_ReturnsServiceUnavailable()
    {
        await using var db = CreateDbContext();
        var handler = CreateHandler(new TaskCanceledException());
        var controller = CreateController(db, handler);

        var result = await controller.Create(CreateInput("pv"), CancellationToken.None);

        var problem = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status503ServiceUnavailable, problem.StatusCode);
    }

    [Fact]
    public async Task Create_WhenAddressIsFound_CreatesPhotovoltaicInstallation()
    {
        await using var db = CreateDbContext();
        var handler = CreateHandler(HttpStatusCode.OK, CreateGeocoderResponse());
        var controller = CreateController(db, handler);

        var result = await controller.Create(CreateInput("pv"), CancellationToken.None);

        var created = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status201Created, created.StatusCode);
        var installation = Assert.IsType<Installation>(created.Value);
        Assert.Equal("Rue du Lac", installation.Street);
        Assert.Equal("pv", installation.EnergyTypeId);
        Assert.Equal("intégré", installation.IntegrationType);
        Assert.Equal("monocristallin", installation.PvCellType);
        Assert.Equal(46.5197, installation.Latitude);
        Assert.Equal(6.6323, installation.Longitude);
    }

    [Fact]
    public async Task Create_WhenAddressIsFoundForNonPhotovoltaic_ClearsPhotovoltaicDetails()
    {
        await using var db = CreateDbContext();
        var handler = CreateHandler(HttpStatusCode.OK, CreateGeocoderResponse());
        var controller = CreateController(db, handler);

        var result = await controller.Create(CreateInput("hydro"), CancellationToken.None);

        var created = Assert.IsType<ObjectResult>(result.Result);
        var installation = Assert.IsType<Installation>(created.Value);
        Assert.Null(installation.IntegrationType);
        Assert.Null(installation.PvCellType);
    }

    private static InstallationInput CreateInput(string energyTypeId) => new()
    {
        Street = "  Rue du Lac  ",
        HouseNumber = " 10 ",
        PostalCode = "1000",
        Locality = " Lausanne ",
        EnergyTypeId = energyTypeId,
        OrientationDegrees = 180,
        SlopeDegrees = 30,
        LengthMeters = 5,
        WidthMeters = 3,
        IntegrationType = "intégré",
        PvCellType = "monocristallin"
    };

    private static Installation CreateInstallation(string energyTypeId) => new()
    {
        Street = "Rue existante",
        HouseNumber = "1",
        PostalCode = "1000",
        Locality = "Lausanne",
        EnergyTypeId = energyTypeId,
        OrientationDegrees = 180,
        SlopeDegrees = 30,
        LengthMeters = 5,
        WidthMeters = 3,
        Latitude = 46.5,
        Longitude = 6.6
    };

    private static InstallationsController CreateController(NreDbContext db, Mock<HttpMessageHandler>? handler = null)
    {
        handler ??= CreateHandler();
        var http = new HttpClient(handler!.Object)
        {
            BaseAddress = new Uri("https://localhost/")
        };
        return new InstallationsController(new InstallationStore(db), new SwissAddressGeocoder(http), new EnergyStore(db));
    }

    private static Mock<HttpMessageHandler> CreateHandler(HttpStatusCode statusCode = HttpStatusCode.OK, object? content = null)
    {
        var handler = new Mock<HttpMessageHandler>(MockBehavior.Loose);
        handler
            .Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(() => new HttpResponseMessage(statusCode)
            {
                Content = JsonContent.Create(content ?? new { results = Array.Empty<object>() })
            });
        return handler;
    }

    private static Mock<HttpMessageHandler> CreateHandler(Exception exception)
    {
        var handler = new Mock<HttpMessageHandler>(MockBehavior.Loose);
        handler
            .Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ThrowsAsync(exception);
        return handler;
    }

    private static object CreateGeocoderResponse() => new
    {
        results = new[]
        {
            new
            {
                attrs = new
                {
                    detail = "Rue du Lac 10, 1000 Lausanne",
                    lat = 46.5197,
                    lon = 6.6323
                }
            }
        }
    };

    private static NreDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<NreDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var db = new NreDbContext(options);
        db.Database.EnsureCreated();
        return db;
    }
}
