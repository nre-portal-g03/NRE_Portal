using System.Net.Http.Json;
using BlazorApp.Models;

namespace BlazorApp.Services
{
    // Seul point d'accès à la WebAPI : les pages ne manipulent plus d'URL ni de JSON.
    // La BaseAddress est injectée par Program.cs.
    public class EnergyApi(HttpClient http)
    {
        private const string Route = "api/renewableenergy";

        public async Task<List<EnergyType>> GetAllAsync() =>
            await http.GetFromJsonAsync<List<EnergyType>>(Route) ?? [];

        // null = énergie inexistante (404). Une WebAPI injoignable lève, elle, une exception.
        public async Task<EnergyType?> GetAsync(string id)
        {
            var response = await http.GetAsync($"{Route}/{Uri.EscapeDataString(id)}");

            return response.IsSuccessStatusCode
                ? await response.Content.ReadFromJsonAsync<EnergyType>()
                : null;
        }
    }
}
