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

// ============================================================================
// TEST DOUBLES — RÉFÉRENCE
// ============================================================================
// 1. Dummy : Object passed around but never used (fills parameter lists).
// 2. Fake  : Working but simplified implementation, not for production (e.g., in-memory DB).
// 3. Stub  : Provides predetermined answers to method calls (controls indirect inputs).
// 4. Mock  : Verifies interactions and call expectations (fails test if expectations aren't met).
// 5. Spy   : Stub variation that records call details to inspect how the object was used.
// ============================================================================

namespace WebAPI.Tests.Controllers;

/// <summary>Vérifie le contrôleur des installations privées.</summary>
public sealed class InstallationsControllerTests
{
    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task GetAll_ReturnsOkWithInstallations()
    {
        // Arrange
        await using var db = CreateDbContext();
        var energy = await db.EnergyTypes.SingleAsync(item => item.Id == "pv");
        db.Installations.Add(CreateInstallation(energy.Id));
        await db.SaveChangesAsync();
        var controller = CreateController(db);

        // Act
        var result = await controller.GetAll(CancellationToken.None);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var installations = Assert.IsAssignableFrom<IEnumerable<Installation>>(ok.Value);
        Assert.Single(installations);
    }

    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task Create_WhenEnergyDoesNotExist_ReturnsValidationProblemWithoutGeocoding()
    {
        // Arrange
        await using var db = CreateDbContext();
        var handler = CreateHandler();
        var controller = CreateController(db, handler);

        // Act
        var result = await controller.Create(CreateInput("unknown"), CancellationToken.None);

        // Assert
        var problem = Assert.IsType<ObjectResult>(result.Result);
        var details = Assert.IsType<ValidationProblemDetails>(problem.Value);
        Assert.Contains(nameof(InstallationInput.EnergyTypeId), details.Errors.Keys);
        handler.Protected().Verify("SendAsync", Times.Never(), ItExpr.IsAny<HttpRequestMessage>(),
            ItExpr.IsAny<CancellationToken>());
    }

    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task Create_WhenAddressIsNotFound_ReturnsValidationProblem()
    {
        // Arrange
        await using var db = CreateDbContext();
        var handler = CreateHandler(HttpStatusCode.OK, new { results = Array.Empty<object>() });
        var controller = CreateController(db, handler);

        // Act
        var result = await controller.Create(CreateInput("pv"), CancellationToken.None);

        // Assert
        var problem = Assert.IsType<ObjectResult>(result.Result);
        var details = Assert.IsType<ValidationProblemDetails>(problem.Value);
        Assert.Contains(nameof(InstallationInput.Street), details.Errors.Keys);
    }

    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task Create_WhenGeocoderIsUnavailable_ReturnsServiceUnavailable()
    {
        // Arrange
        await using var db = CreateDbContext();
        var handler = CreateHandler(new HttpRequestException());
        var controller = CreateController(db, handler);

        // Act
        var result = await controller.Create(CreateInput("pv"), CancellationToken.None);

        // Assert
        var problem = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status503ServiceUnavailable, problem.StatusCode);
    }

    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task Create_WhenGeocoderTimesOut_ReturnsServiceUnavailable()
    {
        // Arrange
        await using var db = CreateDbContext();
        var handler = CreateHandler(new TaskCanceledException());
        var controller = CreateController(db, handler);

        // Act
        var result = await controller.Create(CreateInput("pv"), CancellationToken.None);

        // Assert
        var problem = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status503ServiceUnavailable, problem.StatusCode);
    }

    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task Create_WhenAddressIsFound_CreatesPhotovoltaicInstallation()
    {
        // Arrange
        await using var db = CreateDbContext();
        var handler = CreateHandler(HttpStatusCode.OK, CreateGeocoderResponse());
        var controller = CreateController(db, handler);

        // Act
        var result = await controller.Create(CreateInput("pv"), CancellationToken.None);

        // Assert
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

    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task Create_WhenAddressIsFoundForNonPhotovoltaic_ClearsPhotovoltaicDetails()
    {
        // Arrange
        await using var db = CreateDbContext();
        var handler = CreateHandler(HttpStatusCode.OK, CreateGeocoderResponse());
        var controller = CreateController(db, handler);

        // Act
        var result = await controller.Create(CreateInput("hydro"), CancellationToken.None);

        // Assert
        var created = Assert.IsType<ObjectResult>(result.Result);
        var installation = Assert.IsType<Installation>(created.Value);
        Assert.Null(installation.IntegrationType);
        Assert.Null(installation.PvCellType);
    }

    // Fixture : génère une entrée d'installation pour les tests.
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

    // Fixture : génère une installation pour les tests.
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

    // SUT Factory : construit le contrôleur testé avec ses dépendances.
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

    // Fixture : génère une réponse de géocodage pour les tests.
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
