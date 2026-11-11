using WebAPI.Models;

namespace WebAPI.Data;

/// <summary>Calcule les indicateurs énergétiques sur une année civile.</summary>
public sealed class AnnualEnergySummaryStore(
    EnergyStore energies,
    FederalInstallationSource federalInstallations) : IAnnualEnergySummaryStore
{
    /// <summary>Retourne la production annuelle et la puissance installée de référence.</summary>
    public async Task<AnnualEnergySummary> GetAsync(
        int year,
        CancellationToken cancellationToken = default)
    {
        var energyTypes = await energies.GetAllAsync(cancellationToken);
        var installations = await federalInstallations.DownloadAsync(energyTypes, cancellationToken);

        return new AnnualEnergySummary
        {
            Year = year,
            StartDate = new DateOnly(year, 1, 1),
            EndDate = new DateOnly(year, 12, 31),
            ProductionKwh = energyTypes.Sum(energy => energy.ProductionKwh),
            PowerKw = installations.Sum(installation => installation.PowerKw)
        };
    }
}
