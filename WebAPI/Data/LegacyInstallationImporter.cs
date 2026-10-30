using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using WebAPI.Models;

namespace WebAPI.Data;

public static class LegacyInstallationImporter
{
    public static async Task<(int Imported, int AlreadyPresent)> ImportAsync(
        NreDbContext db, string path, CancellationToken cancellationToken = default)
    {
        await using var stream = File.OpenRead(path);
        var installations = await JsonSerializer.DeserializeAsync<List<Installation>>(
            stream, cancellationToken: cancellationToken) ?? [];

        var ids = installations.Select(installation => installation.Id).ToArray();
        if (ids.Any(id => id == Guid.Empty) || ids.Distinct().Count() != ids.Length)
            throw new InvalidDataException("Le fichier JSON contient des identifiants absents ou répétés.");

        var energyIds = await db.EnergyTypes.Select(energy => energy.Id).ToListAsync(cancellationToken);
        if (installations.Any(installation => !energyIds.Contains(installation.EnergyTypeId)))
            throw new InvalidDataException("Le fichier JSON contient un type d'énergie inconnu.");

        var existingIds = await db.Installations
            .Where(installation => ids.Contains(installation.Id))
            .Select(installation => installation.Id)
            .ToListAsync(cancellationToken);
        var existingIdSet = existingIds.ToHashSet();

        foreach (var installation in installations.Where(installation => !existingIdSet.Contains(installation.Id)))
            db.Installations.Add(installation);

        await db.SaveChangesAsync(cancellationToken);
        return (installations.Count - existingIds.Count, existingIds.Count);
    }
}
