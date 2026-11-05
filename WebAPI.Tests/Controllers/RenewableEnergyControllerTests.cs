using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI.Controllers;
using WebAPI.Data;

namespace WebAPI.Tests.Controllers;

/// <summary>Vérifie le contrôleur des types d’énergie.</summary>
public sealed class RenewableEnergyControllerTests
{
    [Fact]
    public async Task GetAll_ReturnsOkWithSeededEnergies()
    {
        await using var db = CreateDbContext();
        var controller = new RenewableEnergyController(new EnergyStore(db));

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
        var controller = new RenewableEnergyController(new EnergyStore(db));

        var result = await controller.GetById("PV", CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var energy = Assert.IsType<WebAPI.Models.EnergyType>(ok.Value);
        Assert.Equal("pv", energy.Id);
    }

    [Fact]
    public async Task GetById_WhenEnergyDoesNotExist_ReturnsNotFound()
    {
        await using var db = CreateDbContext();
        var controller = new RenewableEnergyController(new EnergyStore(db));

        var result = await controller.GetById("unknown", CancellationToken.None);

        Assert.IsType<NotFoundResult>(result.Result);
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
