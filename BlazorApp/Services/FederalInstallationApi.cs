using System.Net.Http.Json;
using BlazorApp.Models;

namespace BlazorApp.Services;

/// <summary>Client HTTP d’accès au registre fédéral des installations.</summary>
public sealed class FederalInstallationApi(HttpClient http)
{
    private const string Route = "api/federal-installations";

    /// <summary>Récupère les installations fédérales depuis la WebAPI.</summary>
    /// <returns>Les installations retournées par l’API, ou une liste vide.</returns>
    public async Task<List<FederalInstallation>> GetAllAsync() =>
        await http.GetFromJsonAsync<List<FederalInstallation>>(Route) ?? [];
}
