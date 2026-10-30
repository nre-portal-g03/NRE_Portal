using System.Net.Http.Json;
using BlazorApp.Models;

namespace BlazorApp.Services;

public sealed class InstallationApi(HttpClient http)
{
    private const string Route = "api/installations";

    public async Task<List<Installation>> GetAllAsync() =>
        await http.GetFromJsonAsync<List<Installation>>(Route) ?? [];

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
