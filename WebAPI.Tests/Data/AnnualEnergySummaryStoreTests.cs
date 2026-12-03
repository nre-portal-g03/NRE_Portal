using System.IO.Compression;
using System.Net;
using Microsoft.EntityFrameworkCore;
using Moq;
using Moq.Protected;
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

namespace WebAPI.Tests.Data;

/// <summary>Vérifie le calcul du résumé annuel.</summary>
public sealed class AnnualEnergySummaryStoreTests
{
    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task GetAsync_ReturnsAnnualProductionAndAveragePower()
    {
        // Arrange
        await using var db = CreateDbContext();
        var handler = new Mock<HttpMessageHandler>();
        handler.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new ByteArrayContent(CreateArchive())
            });
        using var http = new HttpClient(handler.Object)
        {
            BaseAddress = new Uri("https://localhost/")
        };
        var store = new AnnualEnergySummaryStore(
            new EnergyStore(db), new FederalInstallationSource(http));

        // Act
        var result = await store.GetAsync(2024);

        // Assert
        Assert.Equal(2024, result.Year);
        Assert.Equal(new DateOnly(2024, 1, 1), result.StartDate);
        Assert.Equal(new DateOnly(2024, 12, 31), result.EndDate);
        Assert.Equal(681_000_000, result.ProductionKwh);
        Assert.Equal(12.5, result.PowerKw);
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
