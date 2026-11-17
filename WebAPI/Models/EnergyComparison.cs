namespace WebAPI.Models;

/// <summary>Compare la production d’un type d’énergie entre deux années consécutives.</summary>
public sealed class EnergyComparison
{
    /// <summary>Identifiant technique du type d’énergie.</summary>
    public string EnergyTypeId { get; init; } = string.Empty;

    /// <summary>Nom affiché du type d’énergie.</summary>
    public string EnergyTypeName { get; init; } = string.Empty;

    /// <summary>Année N.</summary>
    public int Year { get; init; }

    /// <summary>Production de l’année N, en kWh.</summary>
    public double ProductionKwh { get; init; }

    /// <summary>Année N-1.</summary>
    public int PreviousYear { get; init; }

    /// <summary>Production de l’année N-1, en kWh.</summary>
    public double PreviousProductionKwh { get; init; }
}
