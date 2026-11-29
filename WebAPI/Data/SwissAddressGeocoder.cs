using System.Net.Http.Json;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace WebAPI.Data;

/// <summary>Interroge le service de géocodage d’adresses de swisstopo.</summary>
public sealed class SwissAddressGeocoder(HttpClient http)
{
    /// <summary>Recherche les coordonnées correspondant à une adresse suisse.</summary>
    /// <param name="street">Nom de la rue.</param>
    /// <param name="houseNumber">Numéro de bâtiment.</param>
    /// <param name="postalCode">Code postal.</param>
    /// <param name="locality">Localité.</param>
    /// <param name="cancellationToken">Jeton d’annulation de l’appel HTTP.</param>
    /// <returns>Les coordonnées latitude/longitude, ou <see langword="null"/> si aucune adresse ne correspond.</returns>
    public async Task<(double Latitude, double Longitude)?> FindAsync(
        string street, string houseNumber, string postalCode, string locality,
        CancellationToken cancellationToken = default)
    {
        var address = $"{street.Trim()} {houseNumber.Trim()} {postalCode.Trim()} {locality.Trim()}";
        var url = $"rest/services/ech/SearchServer?searchText={Uri.EscapeDataString(address)}&type=locations&origins=address";
        var response = await http.GetFromJsonAsync<SearchResponse>(url, cancellationToken);

        var result = response?.Results.FirstOrDefault(item =>
            ContainsStreet(item.Attrs.Detail, street.Trim()) &&
            ContainsWholeToken(item.Attrs.Detail, postalCode.Trim()) &&
            ContainsWholeToken(item.Attrs.Detail, houseNumber.Trim()) &&
            item.Attrs.Lat is >= -90 and <= 90 && item.Attrs.Lon is >= -180 and <= 180);

        return result is null ? null : (result.Attrs.Lat, result.Attrs.Lon);
    }

    private static bool ContainsWholeToken(string text, string value) =>
        Regex.IsMatch(text, $@"(?<!\w){Regex.Escape(value)}(?!\w)", RegexOptions.IgnoreCase);

    private static bool ContainsStreet(string detail, string street) =>
        Normalize(detail).Contains(Normalize(street) + " ", StringComparison.Ordinal);

    private static string Normalize(string text)
    {
        var decomposed = text.Normalize(NormalizationForm.FormD);
        var withoutAccents = new StringBuilder(decomposed.Length);
        foreach (var character in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
            {
                withoutAccents.Append(character);
            }
        }

        return Regex.Replace(withoutAccents.ToString().ToLowerInvariant(), @"[^\p{L}\p{N}]+", " ").Trim();
    }

    private sealed class SearchResponse
    {
        public List<SearchResult> Results { get; set; } = [];
    }

    private sealed class SearchResult
    {
        public SearchAttributes Attrs { get; set; } = new();
    }

    private sealed class SearchAttributes
    {
        public string Detail { get; set; } = string.Empty;
        public double Lat { get; set; }
        public double Lon { get; set; }
    }
}
