using Microsoft.EntityFrameworkCore;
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

namespace WebAPI.Tests.Data;

/// <summary>Vérifie l’accès aux installations privées.</summary>
public sealed class InstallationStoreTests
{
    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task GetAllAsync_ReturnsInstallationsOrderedByCreationDateWithEnergy()
    {
        // Arrange
        await using var db = CreateDbContext();
        var energy = await db.EnergyTypes.SingleAsync(item => item.Id == "pv");
        var oldest = CreateInstallation(Guid.NewGuid(), energy.Id, DateTimeOffset.UtcNow.AddDays(-2));
        var newest = CreateInstallation(Guid.NewGuid(), energy.Id, DateTimeOffset.UtcNow.AddDays(-1));
        db.Installations.AddRange(newest, oldest);
        await db.SaveChangesAsync();
        var store = new InstallationStore(db);

        // Act
        var result = await store.GetAllAsync();

        // Assert
        Assert.Equal([oldest.Id, newest.Id], result.Select(installation => installation.Id));
        Assert.All(result, installation => Assert.Equal("Photovoltaïque", installation.EnergyTypeName));
    }

    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task AddAsync_PersistsAndReturnsInstallation()
    {
        // Arrange
        await using var db = CreateDbContext();
        var energy = await db.EnergyTypes.SingleAsync(item => item.Id == "pv");
        var installation = CreateInstallation(Guid.NewGuid(), energy.Id, DateTimeOffset.UtcNow);
        var store = new InstallationStore(db);

        // Act
        var result = await store.AddAsync(installation);

        // Assert
        Assert.Same(installation, result);
        var persisted = await db.Installations.SingleAsync(item => item.Id == installation.Id);
        Assert.Equal(installation.Street, persisted.Street);
        Assert.Equal(installation.EnergyTypeId, persisted.EnergyTypeId);
    }

    // Fixture : génère une installation pour les tests.
    private static Installation CreateInstallation(Guid id, string energyTypeId, DateTimeOffset createdAt) => new()
    {
        Id = id,
        Street = "Rue du Lac",
        HouseNumber = "10",
        PostalCode = "1000",
        Locality = "Lausanne",
        EnergyTypeId = energyTypeId,
        OrientationDegrees = 180,
        SlopeDegrees = 30,
        LengthMeters = 5,
        WidthMeters = 3,
        Latitude = 46.5197,
        Longitude = 6.6323,
        CreatedAt = createdAt
    };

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
