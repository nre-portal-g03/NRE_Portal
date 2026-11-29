using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using Moq.Protected;
using WebAPI.Controllers;
using WebAPI.Data;
using WebAPI.Models;

namespace WebAPI.Tests.Controllers;

/// <summary>Vérifie le contrôleur des types d’énergie.</summary>
public sealed class RenewableEnergyControllerTests
{
    [Fact]
    public async Task GetAll_ReturnsOkWithSeededEnergies()
    {
        await using var db = CreateDbContext();
        var controller = CreateController(db);

        var result = await controller.GetAll(CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var energies = Assert.IsAssignableFrom<IEnumerable<WebAPI.Models.EnergyType>>(ok.Value);
        Assert.Equal(4, energies.Count());
        Assert.Equal("Biogaz", energies.First().Name);
    }

    [Fact]
    public async Task GetById_WhenEnergyExists_ReturnsOkWithEnergy()
    {
        await using var db = CreateDbContext();
        var controller = CreateController(db);

        var result = await controller.GetById("PV", CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var energy = Assert.IsType<WebAPI.Models.EnergyType>(ok.Value);
        Assert.Equal("pv", energy.Id);
    }

    [Fact]
    public async Task GetById_WhenEnergyDoesNotExist_ReturnsNotFound()
    {
        await using var db = CreateDbContext();
        var controller = CreateController(db);

        var result = await controller.GetById("unknown", CancellationToken.None);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task GetSummary_ReturnsRequestedYearAndIndicators()
    {
        await using var db = CreateDbContext();
        var expected = new AnnualEnergySummary
        {
            Year = 2026,
            ProductionKwh = 100,
            PowerKw = 25
        };
        var summaries = new Mock<IAnnualEnergySummaryStore>();
        summaries.Setup(store => store.GetAsync(2026, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);
        var controller = new RenewableEnergyController(
            new EnergyStore(db), summaries.Object, CreateProductionSource(), Mock.Of<IEnergyComparisonStore>());

        var result = await controller.GetSummary(2026, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(expected, ok.Value);
    }

    [Fact]
    public async Task GetSummary_WhenYearIsInvalid_ReturnsBadRequest()
    {
        await using var db = CreateDbContext();
        var summaries = new Mock<IAnnualEnergySummaryStore>();
        var controller = new RenewableEnergyController(
            new EnergyStore(db), summaries.Object, CreateProductionSource(), Mock.Of<IEnergyComparisonStore>());

        var result = await controller.GetSummary(0, CancellationToken.None);

        Assert.IsType<BadRequestObjectResult>(result.Result);
        summaries.Verify(store => store.GetAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetHistory_ReturnsAnnualProductionFromSwissgrid()
    {
        await using var db = CreateDbContext();
        var csv = "Datum,Energietraeger,Produktion_GWh\n2023-01-01,Photovoltaik,10\n2024-01-01,Photovoltaik,12.5\n";
        var controller = new RenewableEnergyController(
            new EnergyStore(db), Mock.Of<IAnnualEnergySummaryStore>(), CreateProductionSource(csv),
            Mock.Of<IEnergyComparisonStore>());

        var result = await controller.GetHistory(CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var history = Assert.IsAssignableFrom<IReadOnlyList<AnnualEnergySummary>>(ok.Value);
        Assert.Equal(2, history.Count);
        Assert.Equal(2024, history[^1].Year);
        Assert.Equal(12_500_000, history[^1].ProductionKwh);
    }

    [Fact]
    public async Task GetComparison_WhenYearIsAbsent_LetsTheStoreChooseTheYear()
    {
        await using var db = CreateDbContext();
        var expected = new[] { new EnergyComparison { EnergyTypeId = "pv", Year = 2025, PreviousYear = 2024 } };
        var comparisons = new Mock<IEnergyComparisonStore>();
        comparisons.Setup(store => store.GetAsync(null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);
        var controller = new RenewableEnergyController(
            new EnergyStore(db), Mock.Of<IAnnualEnergySummaryStore>(), CreateProductionSource(), comparisons.Object);

        var result = await controller.GetComparison(null, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(expected, ok.Value);
    }

    [Fact]
    public async Task GetComparison_WhenYearIsInvalid_ReturnsBadRequest()
    {
        await using var db = CreateDbContext();
        var comparisons = new Mock<IEnergyComparisonStore>();
        var controller = new RenewableEnergyController(
            new EnergyStore(db), Mock.Of<IAnnualEnergySummaryStore>(), CreateProductionSource(), comparisons.Object);

        var result = await controller.GetComparison(0, CancellationToken.None);

        Assert.IsType<BadRequestObjectResult>(result.Result);
        comparisons.Verify(store => store.GetAsync(It.IsAny<int?>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    private static RenewableEnergyController CreateController(NreDbContext db) =>
        new(new EnergyStore(db), Mock.Of<IAnnualEnergySummaryStore>(), CreateProductionSource(),
            Mock.Of<IEnergyComparisonStore>());

    private static SwissgridProductionSource CreateProductionSource(string csv = "")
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
