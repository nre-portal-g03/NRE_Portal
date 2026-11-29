using WebAPI.Models;

namespace WebAPI.Data;

/// <summary>Compare la production Swissgrid par type d’énergie entre deux années consécutives.</summary>
public sealed class EnergyComparisonStore(
    SwissgridProductionSource production,
    EnergyStore energies) : IEnergyComparisonStore
{
    /// <summary>Retourne la production N et N-1 de chaque type d’énergie.</summary>
    public async Task<IReadOnlyList<EnergyComparison>> GetAsync(
        int? year,
        CancellationToken cancellationToken = default)
    {
        var energyTypes = await energies.GetAllAsync(cancellationToken);
        var rows = await production.GetAnnualProductionByEnergyTypeAsync(cancellationToken);

        if (year is null && rows.Count == 0)
        {
            return [];
        }

        var requestedYear = year ?? rows.Max(row => row.Year);
        var productions = rows.ToDictionary(row => (row.Year, row.EnergyTypeId), row => row.ProductionKwh);

        // Un groupe de barres par type de la base, même sans donnée Swissgrid pour l'année.
        return energyTypes
            .Select(energy => new EnergyComparison
            {
                EnergyTypeId = energy.Id,
                EnergyTypeName = energy.Name,
                Year = requestedYear,
                ProductionKwh = productions.GetValueOrDefault((requestedYear, energy.Id)),
                PreviousYear = requestedYear - 1,
                PreviousProductionKwh = productions.GetValueOrDefault((requestedYear - 1, energy.Id))
            })
            .ToList();
    }
}
