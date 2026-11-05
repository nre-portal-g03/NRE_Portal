using Microsoft.EntityFrameworkCore;
using WebAPI.Models;

namespace WebAPI.Data;

/// <summary>Accède aux installations privées persistées dans la base de données.</summary>
public sealed class InstallationStore(NreDbContext db)
{
    /// <summary>Retourne les installations triées par date de création.</summary>
    /// <param name="cancellationToken">Jeton d’annulation de l’opération.</param>
    /// <returns>Les installations avec leur type d’énergie.</returns>
    public async Task<IReadOnlyList<Installation>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await db.Installations.AsNoTracking()
            .Include(installation => installation.EnergyType)
            .OrderBy(installation => installation.CreatedAt)
            .ToListAsync(cancellationToken);

    /// <summary>Ajoute une installation et valide la transaction en base.</summary>
    /// <param name="installation">Installation à enregistrer.</param>
    /// <param name="cancellationToken">Jeton d’annulation de l’opération.</param>
    /// <returns>L’installation enregistrée.</returns>
    public async Task<Installation> AddAsync(Installation installation, CancellationToken cancellationToken = default)
    {
        db.Installations.Add(installation);
        await db.SaveChangesAsync(cancellationToken);
        return installation;
    }
}
