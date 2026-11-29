using System.Net.Http.Json;
using BlazorApp.Models;

namespace BlazorApp.Services
{
    // Seul point d'accès à la WebAPI : les pages ne manipulent plus d'URL ni de JSON.
    // La BaseAddress est injectée par Program.cs.
    /// <summary>Client HTTP d’accès aux types d’énergie de la WebAPI.</summary>
    public class EnergyApi(HttpClient http)
    {
        private const string Route = "api/renewableenergy";
        private const string SummaryRoute = $"{Route}/summary";
        private const string HistoryRoute = $"{Route}/history";
        private const string ComparisonRoute = $"{Route}/comparison";

        /// <summary>Récupère tous les types d’énergie.</summary>
        /// <returns>Les types d’énergie retournés par l’API, ou une liste vide.</returns>
        public async Task<List<EnergyType>> GetAllAsync() =>
            await http.GetFromJsonAsync<List<EnergyType>>(Route) ?? [];

        /// <summary>Récupère les indicateurs énergétiques sur une année civile.</summary>
        public async Task<AnnualEnergySummary> GetSummaryAsync(int year) =>
            await http.GetFromJsonAsync<AnnualEnergySummary>($"{SummaryRoute}?year={year}")
            ?? throw new InvalidOperationException("Le résumé annuel est absent de la réponse API.");

        /// <summary>Récupère les dix dernières années de production.</summary>
        public async Task<List<AnnualEnergySummary>> GetHistoryAsync() =>
            await http.GetFromJsonAsync<List<AnnualEnergySummary>>(HistoryRoute) ?? [];

        /// <summary>Récupère la production N et N-1 de chaque type d’énergie.</summary>
        /// <param name="year">Année N, ou la dernière année disponible si elle est absente.</param>
        public async Task<List<EnergyComparison>> GetComparisonAsync(int? year = null) =>
            await http.GetFromJsonAsync<List<EnergyComparison>>(
                year is null ? ComparisonRoute : $"{ComparisonRoute}?year={year}") ?? [];

        // null = énergie inexistante (404). Une WebAPI injoignable lève, elle, une exception.
        /// <summary>Récupère un type d’énergie par identifiant.</summary>
        /// <param name="id">Identifiant à rechercher.</param>
        /// <returns>Le type trouvé, ou <see langword="null"/> si l’API renvoie 404.</returns>
        public async Task<EnergyType?> GetAsync(string id)
        {
            var response = await http.GetAsync($"{Route}/{Uri.EscapeDataString(id)}");

            return response.IsSuccessStatusCode
                ? await response.Content.ReadFromJsonAsync<EnergyType>()
                : null;
        }
    }
}
