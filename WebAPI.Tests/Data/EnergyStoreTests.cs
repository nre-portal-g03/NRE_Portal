using Microsoft.EntityFrameworkCore;
using WebAPI.Data;
using Xunit;

namespace WebAPI.Tests.Data;

/// <summary>Vérifie l’accès aux types d’énergie.</summary>
public sealed class EnergyStoreTests
{
    [Fact]
    public async Task GetAllAsync_ReturnsEnergiesOrderedByName()
    {
        await using var db = CreateDbContext();
        var store = new EnergyStore(db);

        var result = await store.GetAllAsync();

        Assert.Equal(["Biogaz", "Éolien", "Mini-hydraulique", "Photovoltaïque"],
            result.Select(energy => energy.Name));
    }

    [Fact]
    public async Task FindAsync_ReturnsEnergyUsingCaseInsensitiveId()
    {
        await using var db = CreateDbContext();
        var store = new EnergyStore(db);

        var result = await store.FindAsync("PV");

        Assert.NotNull(result);
        Assert.Equal("pv", result.Id);
    }

    [Fact]
    public async Task FindAsync_WhenIdDoesNotExist_ReturnsNull()
    {
        await using var db = CreateDbContext();
        var store = new EnergyStore(db);

        var result = await store.FindAsync("unknown");

        Assert.Null(result);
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
