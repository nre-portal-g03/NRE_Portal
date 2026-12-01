using Microsoft.EntityFrameworkCore;
using WebAPI.Data;
using Xunit;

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

/// <summary>Vérifie l’accès aux types d’énergie.</summary>
public sealed class EnergyStoreTests
{
    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task GetAllAsync_ReturnsEnergiesOrderedByName()
    {
        // Arrange
        await using var db = CreateDbContext();
        var store = new EnergyStore(db);

        // Act
        var result = await store.GetAllAsync();

        // Assert
        Assert.Equal(["Biogaz", "Éolien", "Mini-hydraulique", "Photovoltaïque"],
            result.Select(energy => energy.Name));
    }

    [Fact]
    public async Task GetAllAsync_ReturnsPercentagesThatRepresentACompleteDistribution()
    {
        // Arrange
        await using var db = CreateDbContext();
        var store = new EnergyStore(db);

        // Act
        var result = await store.GetAllAsync();

        // Assert
        Assert.Equal(100f, result.Sum(energy => energy.SharePercentage));
    }

    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task FindAsync_ReturnsEnergyUsingCaseInsensitiveId()
    {
        // Arrange
        await using var db = CreateDbContext();
        var store = new EnergyStore(db);

        // Act
        var result = await store.FindAsync("PV");

        // Assert
        Assert.NotNull(result);
        Assert.Equal("pv", result.Id);
    }

    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task FindAsync_WhenIdDoesNotExist_ReturnsNull()
    {
        // Arrange
        await using var db = CreateDbContext();
        var store = new EnergyStore(db);

        // Act
        var result = await store.FindAsync("unknown");

        // Assert
        Assert.Null(result);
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
