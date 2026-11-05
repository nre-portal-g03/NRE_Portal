using System.Globalization;
using System.IO.Compression;
using WebAPI.Models;

namespace WebAPI.Data;

// Registre des installations de production d'électricité de l'OFEN (opendata.swiss).
/// <summary>Télécharge et transforme le registre des installations de l’OFEN.</summary>
public sealed class FederalInstallationSource(HttpClient http)
{
    private const string ArchivePath =
        "ch.bfe.elektrizitaetsproduktionsanlagen/csv/2056/ch.bfe.elektrizitaetsproduktionsanlagen.zip";
    private const string PlantFileName = "ElectricityProductionPlant.csv";
    private const string Canton = "VS";

    // Sous-catégories du catalogue OFEN (SubCategoryCatalogue.csv) -> types d'énergie du portail.
    private static readonly Dictionary<string, string> EnergyTypeIds = new()
    {
        ["subcat_1"] = "hydro",
        ["subcat_2"] = "pv",
        ["subcat_3"] = "eolien",
        ["subcat_4"] = "biogaz"
    };

    /// <summary>Télécharge l’archive OFEN et extrait les installations valides du Valais.</summary>
    /// <param name="energies">Types d’énergie utilisés pour enrichir les résultats.</param>
    /// <param name="cancellationToken">Jeton d’annulation de l’opération.</param>
    /// <returns>Les installations fédérales transformées en coordonnées WGS84.</returns>
    public async Task<IReadOnlyList<FederalInstallation>> DownloadAsync(
        IReadOnlyList<EnergyType> energies, CancellationToken cancellationToken = default)
    {
        using var archiveData = new MemoryStream();
        await using (var download = await http.GetStreamAsync(ArchivePath, cancellationToken))
        {
            await download.CopyToAsync(archiveData, cancellationToken);
        }

        archiveData.Position = 0;
        using var archive = new ZipArchive(archiveData, ZipArchiveMode.Read);
        var entry = archive.GetEntry(PlantFileName)
            ?? throw new InvalidDataException($"L'archive de l'OFEN ne contient pas {PlantFileName}.");

        using var reader = new StreamReader(entry.Open());
        var header = (await reader.ReadLineAsync(cancellationToken))?.Split(',')
            ?? throw new InvalidDataException($"{PlantFileName} est vide.");
        int Column(string name) => Array.IndexOf(header, name) is var index and >= 0
            ? index
            : throw new InvalidDataException($"{PlantFileName} n'a pas de colonne {name}.");

        var id = Column("xtf_id");
        var address = Column("Address");
        var postalCode = Column("PostCode");
        var locality = Column("Municipality");
        var canton = Column("Canton");
        var commissioning = Column("BeginningOfOperation");
        var power = Column("TotalPower");
        var subCategory = Column("SubCategory");
        var east = Column("_x");
        var north = Column("_y");

        var energyNames = energies.ToDictionary(energy => energy.Id, energy => energy.Name);
        var installations = new List<FederalInstallation>();
        while (await reader.ReadLineAsync(cancellationToken) is { } line)
        {
            var fields = line.Split(',');
            if (fields.Length != header.Length || fields[canton] != Canton) continue;
            if (!EnergyTypeIds.TryGetValue(fields[subCategory], out var energyTypeId)) continue;
            if (!TryParseNumber(fields[east], out var eastMeters) ||
                !TryParseNumber(fields[north], out var northMeters)) continue;

            var (latitude, longitude) = ToWgs84(eastMeters, northMeters);
            installations.Add(new FederalInstallation
            {
                Id = fields[id],
                Address = fields[address].Trim(),
                PostalCode = fields[postalCode].Trim(),
                Locality = fields[locality].Trim(),
                EnergyTypeId = energyTypeId,
                EnergyTypeName = energyNames.GetValueOrDefault(energyTypeId, energyTypeId),
                PowerKw = TryParseNumber(fields[power], out var powerKw) ? powerKw : 0,
                CommissioningDate = DateOnly.TryParseExact(fields[commissioning], "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ? date : null,
                Latitude = latitude,
                Longitude = longitude
            });
        }

        return installations;
    }

    private static bool TryParseNumber(string text, out double value) =>
        double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);

    // Formules approchées de swisstopo, MN95 (LV95) -> WGS84, précision de l'ordre du mètre.
    private static (double Latitude, double Longitude) ToWgs84(double east, double north)
    {
        var y = (east - 2_600_000) / 1_000_000;
        var x = (north - 1_200_000) / 1_000_000;

        var longitude = 2.6779094 + 4.728982 * y + 0.791484 * y * x + 0.1306 * y * x * x
            - 0.0436 * y * y * y;
        var latitude = 16.9023892 + 3.238272 * x - 0.270978 * y * y - 0.002528 * x * x
            - 0.0447 * y * y * x - 0.0140 * x * x * x;

        return (latitude * 100 / 36, longitude * 100 / 36);
    }
}
