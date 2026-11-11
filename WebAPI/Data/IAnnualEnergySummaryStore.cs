using WebAPI.Models;

namespace WebAPI.Data;

/// <summary>Fournit les indicateurs énergétiques annuels.</summary>
public interface IAnnualEnergySummaryStore
{
    /// <summary>Retourne le résumé de l’année demandée.</summary>
    Task<AnnualEnergySummary> GetAsync(int year, CancellationToken cancellationToken = default);
}
