using System.IO.Compression;
using System.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Moq;
using Moq.Protected;
using WebAPI.Controllers;
using WebAPI.Data;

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

/// <summary>Vérifie le contrôleur des installations fédérales.</summary>
public sealed class FederalInstallationsControllerTests
{
    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task GetAll_WhenSourceSucceeds_ReturnsInstallations()
    {
        
        // Arrange
        await using var db = CreateDbContext(); // Fake : "an in-memory database replacing a real database"
        var handler = CreateHandler(CreateArchive()); // Mock utilisé comme stub HTTP : fournit une archive prédéfinie
        var controller = CreateController(db, handler);

        // Act
        var result = await controller.GetAll(CancellationToken.None);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var installations = Assert.IsAssignableFrom<IEnumerable<WebAPI.Models.FederalInstallation>>(ok.Value);
        var installation = Assert.Single(installations);
        Assert.Equal("plant-1", installation.Id);
        Assert.Equal("pv", installation.EnergyTypeId);
        Assert.Equal("Photovoltaïque", installation.EnergyTypeName);
    }

    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task GetAll_WhenCalledTwice_UsesCachedInstallations()
    {
        // Arrange
        await using var db = CreateDbContext(); // Fake : "an in-memory database replacing a real database"
        var handler = CreateHandler(CreateArchive()); // Mock HTTP vérifié après les deux appels
        var controller = CreateController(db, handler);

        // Act
        await controller.GetAll(CancellationToken.None);
        await controller.GetAll(CancellationToken.None);

        // Assert
        handler.Protected().Verify("SendAsync", Times.Once(), ItExpr.IsAny<HttpRequestMessage>(),
            ItExpr.IsAny<CancellationToken>());
    }

    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task GetAll_WhenSourceRequestFails_ReturnsServiceUnavailable()
    {
        // Arrange
        await using var db = CreateDbContext(); // Fake : "an in-memory database replacing a real database"
        var handler = CreateHandler(new HttpRequestException()); // Mock utilisé comme stub : force une HttpRequestException
        var controller = CreateController(db, handler);

        // Act
        var result = await controller.GetAll(CancellationToken.None);

        // Assert
        var problem = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status503ServiceUnavailable, problem.StatusCode);
    }

    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task GetAll_WhenSourceTimesOut_ReturnsServiceUnavailable()
    {
        // Arrange
        await using var db = CreateDbContext(); // Fake : "an in-memory database replacing a real database"
        var handler = CreateHandler(new TaskCanceledException()); // Mock utilisé comme stub : force une TaskCanceledException
        var controller = CreateController(db, handler);

        // Act
        var result = await controller.GetAll(CancellationToken.None);

        // Assert
        var problem = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status503ServiceUnavailable, problem.StatusCode);
    }

    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task GetAll_WhenSourceArchiveIsInvalid_ReturnsBadGateway()
    {
        // Arrange
        await using var db = CreateDbContext(); // Fake : "an in-memory database replacing a real database"
        var handler = CreateHandler([1, 2, 3]); // Mock utilisé comme stub : fournit une archive invalide prédéfinie
        var controller = CreateController(db, handler);

        // Act
        var result = await controller.GetAll(CancellationToken.None);

        // Assert
        var problem = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status502BadGateway, problem.StatusCode);
    }

    // SUT Factory: Private helper method to instantiate the controller (System Under Test) with its dependencies.
    private static FederalInstallationsController CreateController(
        NreDbContext db, Mock<HttpMessageHandler> handler)
    {
        var http = new HttpClient(handler.Object)
        {
            BaseAddress = new Uri("https://localhost/")
        };
        return new FederalInstallationsController(
            new FederalInstallationSource(http), new EnergyStore(db), new MemoryCache(new MemoryCacheOptions()));
    }

    // Factory de mock HTTP configuré comme stub : retourne un contenu prédéfini.
    private static Mock<HttpMessageHandler> CreateHandler(byte[] archive)
    {
        var handler = new Mock<HttpMessageHandler>(MockBehavior.Loose);
        handler
            .Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(() => new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new ByteArrayContent(archive)
            });
        return handler;
    }

    // Factory de mock HTTP configuré pour lever une exception prédéfinie.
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

    // Fixture : génère une archive CSV compressée pour le test.
    private static byte[] CreateArchive()
    {
        using var output = new MemoryStream();
        using (var archive = new ZipArchive(output, ZipArchiveMode.Create, true))
        {
            var entry = archive.CreateEntry("ElectricityProductionPlant.csv");
            using var writer = new StreamWriter(entry.Open());
            writer.WriteLine("xtf_id,Address,PostCode,Municipality,Canton,BeginningOfOperation,TotalPower,SubCategory,_x,_y");
            writer.WriteLine("plant-1,Rue du Lac 10,1000,Lausanne,VS,2020-05-01,12.5,subcat_2,2600000,1200000");
            writer.Flush();
        }

        return output.ToArray();
    }

    // Fake : crée un contexte EF Core utilisant une base de données en mémoire.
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
