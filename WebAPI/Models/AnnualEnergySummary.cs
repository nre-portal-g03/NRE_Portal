namespace WebAPI.Models;

/// <summary>Résumé des indicateurs énergétiques sur une année civile.</summary>
public sealed class AnnualEnergySummary
{
    /// <summary>Année civile concernée.</summary>
    public int Year { get; init; }

    /// <summary>Premier jour de la période.</summary>
    public DateOnly StartDate { get; init; }

    /// <summary>Dernier jour de la période.</summary>
    public DateOnly EndDate { get; init; }

    /// <summary>Production totale sur la période, en kWh.</summary>
    public double ProductionKwh { get; init; }

    /// <summary>Puissance installée de référence, en kW.</summary>
    public double PowerKw { get; init; }
}
