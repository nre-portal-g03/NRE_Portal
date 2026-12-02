using System.Globalization;
using WebAPI.Models;

namespace WebAPI.Data;

/// <summary>Télécharge les données de production électrique Swissgrid.</summary>
public sealed class SwissgridProductionSource(HttpClient http)
{
    private const string CsvRoute = "ogd104_stromproduktion_swissgrid.csv";

    // Porteurs d'énergie Swissgrid -> types d'énergie du portail. Flusskraft et Thermische
    // sont des approximations : le CSV ne distingue ni la mini-hydraulique ni le biogaz.
    private static readonly Dictionary<string, string> EnergyTypeIds = new()
    {
        ["Photovoltaik"] = "pv",
        ["Wind"] = "eolien",
        ["Flusskraft"] = "hydro",
        ["Thermische"] = "biogaz"
    };

    /// <summary>Récupère le CSV public de production électrique.</summary>
    public Task<string> DownloadAsync(CancellationToken cancellationToken = default) =>
        http.GetStringAsync(CsvRoute, cancellationToken);

    /// <summary>Transforme le CSV en résumés annuels de production.</summary>
    public async Task<IReadOnlyList<AnnualEnergySummary>> GetAnnualSummariesAsync(
        CancellationToken cancellationToken = default)
    {
        var csv = await DownloadAsync(cancellationToken);
        var annualProduction = csv
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Skip(1)
            .Select(ParseLine)
            .Where(item => item is not null && EnergyTypeIds.ContainsKey(item.Value.Carrier))
            .GroupBy(item => item!.Value.Year)
            .OrderBy(group => group.Key)
            .Select(group => CreateSummary(group.Key, group.Sum(item => item!.Value.ProductionGwh)))
            .TakeLast(10)
            .ToList();

        return annualProduction;
    }

    /// <summary>Agrège la production annuelle par type d’énergie du portail, en kWh.</summary>
    public async Task<IReadOnlyList<(int Year, string EnergyTypeId, double ProductionKwh)>>
        GetAnnualProductionByEnergyTypeAsync(CancellationToken cancellationToken = default)
    {
        var csv = await DownloadAsync(cancellationToken);

        return csv
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Skip(1)
            .Select(ParseLine)
            .Where(item => item is not null && EnergyTypeIds.ContainsKey(item.Value.Carrier))
            .GroupBy(item => (item!.Value.Year, EnergyTypeId: EnergyTypeIds[item.Value.Carrier]))
            .OrderBy(group => group.Key.Year)
            .Select(group => (group.Key.Year, group.Key.EnergyTypeId,
                ProductionKwh: group.Sum(item => item!.Value.ProductionGwh) * 1_000_000))
            .ToList();
    }

    private static (int Year, string Carrier, double ProductionGwh)? ParseLine(string line)
    {
        var columns = line.Split(',');

        return columns.Length >= 3
            && DateOnly.TryParseExact(columns[0], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            && double.TryParse(columns[2], NumberStyles.Float, CultureInfo.InvariantCulture, out var production)
            && IsValidProduction(production)
                ? (date.Year, columns[1], production)
                : null;
    }

    private static bool IsValidProduction(double production) => production >= 0;

    private static AnnualEnergySummary CreateSummary(int year, double productionGwh)
    {
        var productionKwh = productionGwh * 1_000_000;
        var hours = DateTime.IsLeapYear(year) ? 8_784 : 8_760;

        return new AnnualEnergySummary
        {
            Year = year,
            StartDate = new DateOnly(year, 1, 1),
            EndDate = new DateOnly(year, 12, 31),
            ProductionKwh = productionKwh,
            PowerKw = productionKwh / hours
        };
    }
}
