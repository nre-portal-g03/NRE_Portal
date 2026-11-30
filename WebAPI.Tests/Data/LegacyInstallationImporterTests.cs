using System.Text.Json;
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

/// <summary>Vérifie l’import des installations historiques.</summary>
public sealed class LegacyInstallationImporterTests
{
    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task ImportAsync_ImportsNewInstallationsAndCountsThem()
    {
        // Arrange
        await using var db = CreateDbContext();
        var installations = new[] { CreateInstallation(Guid.NewGuid(), "pv") };
        var path = await CreateJsonFileAsync(installations);

        try
        {
            // Act
            var result = await LegacyInstallationImporter.ImportAsync(db, path);

            // Assert
            Assert.Equal(1, result.Imported);
            Assert.Equal(0, result.AlreadyPresent);
            Assert.Equal(1, await db.Installations.CountAsync());
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task ImportAsync_SkipsExistingInstallationsAndCountsThem()
    {
        // Arrange
        await using var db = CreateDbContext();
        var existing = CreateInstallation(Guid.NewGuid(), "pv");
        db.Installations.Add(existing);
        await db.SaveChangesAsync();
        var newInstallation = CreateInstallation(Guid.NewGuid(), "hydro");
        var path = await CreateJsonFileAsync([existing, newInstallation]);

        try
        {
            // Act
            var result = await LegacyInstallationImporter.ImportAsync(db, path);

            // Assert
            Assert.Equal(1, result.Imported);
            Assert.Equal(1, result.AlreadyPresent);
            Assert.Equal(2, await db.Installations.CountAsync());
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task ImportAsync_WhenIdsAreMissingOrDuplicated_ThrowsInvalidDataException()
    {
        // Arrange
        await using var db = CreateDbContext();
        var id = Guid.NewGuid();
        var path = await CreateJsonFileAsync([
            CreateInstallation(id, "pv"),
            CreateInstallation(id, "pv")
        ]);

        try
        {
            // Act / Assert
            var exception = await Assert.ThrowsAsync<InvalidDataException>(() =>
                LegacyInstallationImporter.ImportAsync(db, path));

            Assert.Equal("Le fichier JSON contient des identifiants absents ou répétés.", exception.Message);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task ImportAsync_WhenEnergyTypeIsUnknown_ThrowsInvalidDataException()
    {
        // Arrange
        await using var db = CreateDbContext();
        var path = await CreateJsonFileAsync([CreateInstallation(Guid.NewGuid(), "unknown")]);

        try
        {
            // Act / Assert
            var exception = await Assert.ThrowsAsync<InvalidDataException>(() =>
                LegacyInstallationImporter.ImportAsync(db, path));

            Assert.Equal("Le fichier JSON contient un type d'énergie inconnu.", exception.Message);
        }
        finally
        {
            File.Delete(path);
        }
    }

    // Fixture : génère une installation pour les tests.
    private static Installation CreateInstallation(Guid id, string energyTypeId) => new()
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
        Longitude = 6.6323
    };

    // Fixture : génère un fichier JSON temporaire pour le test.
    private static async Task<string> CreateJsonFileAsync(IEnumerable<Installation> installations)
    {
        var path = Path.GetTempFileName();
        await using var stream = File.Create(path);
        await JsonSerializer.SerializeAsync(stream, installations);
        return path;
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
