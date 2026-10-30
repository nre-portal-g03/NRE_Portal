using System.Net.Http.Json;
using BlazorApp.Models;

namespace BlazorApp.Services;

public sealed class FederalInstallationApi(HttpClient http)
{
    private const string Route = "api/federal-installations";

    public async Task<List<FederalInstallation>> GetAllAsync() =>
        await http.GetFromJsonAsync<List<FederalInstallation>>(Route) ?? [];
}
