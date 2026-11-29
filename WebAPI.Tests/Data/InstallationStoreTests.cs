using Microsoft.EntityFrameworkCore;
using WebAPI.Data;
using WebAPI.Models;

namespace WebAPI.Tests.Data;

/// <summary>Vérifie l’accès aux installations privées.</summary>
public sealed class InstallationStoreTests
{
    [Fact]
    public async Task GetAllAsync_ReturnsInstallationsOrderedByCreationDateWithEnergy()
    {
        await using var db = CreateDbContext();
        var energy = await db.EnergyTypes.SingleAsync(item => item.Id == "pv");
        var oldest = CreateInstallation(Guid.NewGuid(), energy.Id, DateTimeOffset.UtcNow.AddDays(-2));
        var newest = CreateInstallation(Guid.NewGuid(), energy.Id, DateTimeOffset.UtcNow.AddDays(-1));
        db.Installations.AddRange(newest, oldest);
        await db.SaveChangesAsync();
        var store = new InstallationStore(db);

        var result = await store.GetAllAsync();

        Assert.Equal([oldest.Id, newest.Id], result.Select(installation => installation.Id));
        Assert.All(result, installation => Assert.Equal("Photovoltaïque", installation.EnergyTypeName));
    }

    [Fact]
    public async Task AddAsync_PersistsAndReturnsInstallation()
    {
        await using var db = CreateDbContext();
        var energy = await db.EnergyTypes.SingleAsync(item => item.Id == "pv");
        var installation = CreateInstallation(Guid.NewGuid(), energy.Id, DateTimeOffset.UtcNow);
        var store = new InstallationStore(db);

        var result = await store.AddAsync(installation);

        Assert.Same(installation, result);
        var persisted = await db.Installations.SingleAsync(item => item.Id == installation.Id);
        Assert.Equal(installation.Street, persisted.Street);
        Assert.Equal(installation.EnergyTypeId, persisted.EnergyTypeId);
    }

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
