namespace BlazorApp.Models;

/// <summary>Contrat de lecture de la comparaison de production entre deux années consécutives.</summary>
public sealed class EnergyComparison
{
    /// <summary>Identifiant technique du type d’énergie.</summary>
    public string EnergyTypeId { get; set; } = string.Empty;

    /// <summary>Nom affiché du type d’énergie.</summary>
    public string EnergyTypeName { get; set; } = string.Empty;

    /// <summary>Année N.</summary>
    public int Year { get; set; }

    /// <summary>Production de l’année N, en kWh.</summary>
    public double ProductionKwh { get; set; }

    /// <summary>Année N-1.</summary>
    public int PreviousYear { get; set; }

    /// <summary>Production de l’année N-1, en kWh.</summary>
    public double PreviousProductionKwh { get; set; }
}
