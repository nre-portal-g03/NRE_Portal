using System.Net.Http.Json;
using BlazorApp.Models;

namespace BlazorApp.Services;

/// <summary>Client HTTP d’accès aux installations privées de la WebAPI.</summary>
public sealed class InstallationApi(HttpClient http)
{
    private const string Route = "api/installations";

    /// <summary>Récupère les installations privées.</summary>
    /// <returns>Les installations retournées par l’API, ou une liste vide.</returns>
    public async Task<List<Installation>> GetAllAsync() =>
        await http.GetFromJsonAsync<List<Installation>>(Route) ?? [];

    /// <summary>Crée une installation à partir des données du formulaire.</summary>
    /// <param name="draft">Données de l’installation à envoyer.</param>
    /// <returns>L’installation créée.</returns>
    /// <exception cref="InvalidOperationException">Si l’API refuse la création ou renvoie une réponse vide.</exception>
    public async Task<Installation> CreateAsync(InstallationDraft draft)
    {
        using var response = await http.PostAsJsonAsync(Route, draft);
        if (!response.IsSuccessStatusCode)
        {
            var problem = await response.Content.ReadFromJsonAsync<ApiProblem>();
            var message = problem?.Errors?.Values.SelectMany(errors => errors).FirstOrDefault()
                ?? problem?.Title
                ?? "L'installation n'a pas pu être enregistrée.";
            throw new InvalidOperationException(message);
        }

        return await response.Content.ReadFromJsonAsync<Installation>()
            ?? throw new InvalidOperationException("La réponse du serveur est vide.");
    }

    private sealed class ApiProblem
    {
        public string? Title { get; set; }
        public Dictionary<string, string[]>? Errors { get; set; }
    }
}
