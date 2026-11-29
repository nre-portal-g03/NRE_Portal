using WebAPI.Models;

namespace WebAPI.Data;

/// <summary>Fournit la comparaison de production par type d’énergie entre deux années consécutives.</summary>
public interface IEnergyComparisonStore
{
    /// <summary>Retourne la production N et N-1 de chaque type d’énergie.</summary>
    /// <param name="year">Année N, ou <see langword="null"/> pour la dernière année disponible.</param>
    /// <param name="cancellationToken">Jeton d’annulation de l’opération.</param>
    Task<IReadOnlyList<EnergyComparison>> GetAsync(int? year, CancellationToken cancellationToken = default);
}
