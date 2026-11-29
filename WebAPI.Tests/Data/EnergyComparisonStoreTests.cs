using System.Net;
using Microsoft.EntityFrameworkCore;
using Moq;
using Moq.Protected;
using WebAPI.Data;

namespace WebAPI.Tests.Data;

/// <summary>Vérifie la comparaison de production entre deux années consécutives.</summary>
public sealed class EnergyComparisonStoreTests
{
    [Fact]
    public async Task GetAsync_WhenYearIsAbsent_ComparesLatestCsvYearWithPrevious()
    {
        await using var db = CreateDbContext();
        var csv = "Datum,Energietraeger,Produktion_GWh\n"
            + "2023-01-01,Photovoltaik,8\n2024-01-01,Photovoltaik,10\n2025-01-01,Photovoltaik,12.5\n";
        var store = new EnergyComparisonStore(CreateProductionSource(csv), new EnergyStore(db));

        var result = await store.GetAsync(null);

        var pv = result.Single(comparison => comparison.EnergyTypeId == "pv");
        Assert.Equal("Photovoltaïque", pv.EnergyTypeName);
        Assert.Equal(2025, pv.Year);
        Assert.Equal(12_500_000, pv.ProductionKwh);
        Assert.Equal(2024, pv.PreviousYear);
        Assert.Equal(10_000_000, pv.PreviousProductionKwh);
    }

    [Fact]
    public async Task GetAsync_WhenYearIsProvided_IgnoresTheLatestCsvYear()
    {
        await using var db = CreateDbContext();
        var csv = "Datum,Energietraeger,Produktion_GWh\n"
            + "2024-01-01,Photovoltaik,10\n2025-01-01,Photovoltaik,12.5\n";
        var store = new EnergyComparisonStore(CreateProductionSource(csv), new EnergyStore(db));

        var result = await store.GetAsync(2024);

        var pv = result.Single(comparison => comparison.EnergyTypeId == "pv");
        Assert.Equal(2024, pv.Year);
        Assert.Equal(10_000_000, pv.ProductionKwh);
        Assert.Equal(2023, pv.PreviousYear);
        Assert.Equal(0, pv.PreviousProductionKwh);
    }

    [Fact]
    public async Task GetAsync_ReturnsEveryEnergyTypeOfTheDatabase()
    {
        await using var db = CreateDbContext();
        var store = new EnergyComparisonStore(
            CreateProductionSource("Datum,Energietraeger,Produktion_GWh\n2025-01-01,Photovoltaik,10\n"),
            new EnergyStore(db));

        var result = await store.GetAsync(null);

        Assert.Equal(4, result.Count);
        Assert.All(result, comparison => Assert.Equal(2025, comparison.Year));
        var hydro = result.Single(comparison => comparison.EnergyTypeId == "hydro");
        Assert.Equal(0, hydro.ProductionKwh);
        Assert.Equal(0, hydro.PreviousProductionKwh);
    }

    [Fact]
    public async Task GetAsync_WhenCsvHasNoProductionAndYearIsAbsent_ReturnsEmptyList()
    {
        await using var db = CreateDbContext();
        var store = new EnergyComparisonStore(
            CreateProductionSource("Datum,Energietraeger,Produktion_GWh\n"), new EnergyStore(db));

        var result = await store.GetAsync(null);

        Assert.Empty(result);
    }

    private static SwissgridProductionSource CreateProductionSource(string csv)
    {
        var handler = new Mock<HttpMessageHandler>();
        handler.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(csv)
            });

        return new(new HttpClient(handler.Object)
        {
            BaseAddress = new Uri("https://localhost/")
        });
    }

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
