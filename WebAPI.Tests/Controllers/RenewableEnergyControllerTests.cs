using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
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
        var controller = new RenewableEnergyController(new EnergyStore(db), summaries.Object, CreateProductionSource());

        var result = await controller.GetSummary(2026, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(expected, ok.Value);
    }

    [Fact]
    public async Task GetSummary_WhenYearIsInvalid_ReturnsBadRequest()
    {
        await using var db = CreateDbContext();
        var summaries = new Mock<IAnnualEnergySummaryStore>();
        var controller = new RenewableEnergyController(new EnergyStore(db), summaries.Object, CreateProductionSource());

        var result = await controller.GetSummary(0, CancellationToken.None);

        Assert.IsType<BadRequestObjectResult>(result.Result);
        summaries.Verify(store => store.GetAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    private static RenewableEnergyController CreateController(NreDbContext db) =>
        new(new EnergyStore(db), Mock.Of<IAnnualEnergySummaryStore>(), CreateProductionSource());

    private static SwissgridProductionSource CreateProductionSource() =>
        new(new HttpClient(new Mock<HttpMessageHandler>().Object)
        {
            BaseAddress = new Uri("https://localhost/")
        });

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
