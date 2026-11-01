using Microsoft.EntityFrameworkCore;
using WebAPI.Models;

namespace WebAPI.Data;

/// <summary>Accède aux types d’énergie persistés dans la base de données.</summary>
public sealed class EnergyStore(NreDbContext db)
{
    /// <summary>Retourne les types d’énergie triés par nom.</summary>
    /// <param name="cancellationToken">Jeton d’annulation de l’opération.</param>
    /// <returns>Les types d’énergie disponibles.</returns>
    public async Task<IReadOnlyList<EnergyType>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await db.EnergyTypes.AsNoTracking().OrderBy(energy => energy.Name).ToListAsync(cancellationToken);

    /// <summary>Recherche un type d’énergie par identifiant, sans tenir compte de la casse.</summary>
    /// <param name="id">Identifiant à rechercher.</param>
    /// <param name="cancellationToken">Jeton d’annulation de l’opération.</param>
    /// <returns>Le type trouvé, ou <see langword="null"/>.</returns>
    public Task<EnergyType?> FindAsync(string id, CancellationToken cancellationToken = default) =>
        db.EnergyTypes.FirstOrDefaultAsync(energy => energy.Id == id.ToLowerInvariant(), cancellationToken);
}
