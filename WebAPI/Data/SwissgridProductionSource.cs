namespace WebAPI.Data;

/// <summary>Télécharge les données de production électrique Swissgrid.</summary>
public sealed class SwissgridProductionSource(HttpClient http)
{
    private const string CsvRoute = "ogd104_stromproduktion_swissgrid.csv";

    /// <summary>Récupère le CSV public de production électrique.</summary>
    public Task<string> DownloadAsync(CancellationToken cancellationToken = default) =>
        http.GetStringAsync(CsvRoute, cancellationToken);
}
