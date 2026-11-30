using System.Net;
using System.Net.Http.Json;
using BlazorApp.Components.Pages;
using BlazorApp.Models;
using BlazorApp.Services;
using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Moq.Protected;

// ============================================================================
// TEST DOUBLES — RÉFÉRENCE
// ============================================================================
// 1. Dummy : Object passed around but never used (fills parameter lists).
// 2. Fake  : Working but simplified implementation, not for production (e.g., in-memory DB).
// 3. Stub  : Provides predetermined answers to method calls (controls indirect inputs).
// 4. Mock  : Verifies interactions and call expectations (fails test if expectations aren't met).
// 5. Spy   : Stub variation that records call details to inspect how the object was used.
// ============================================================================

namespace BlazorApp.Tests.Components.Pages;

/// <summary>Vérifie les états de rendu de la page de détail d'une énergie.</summary>
public sealed class EnergyDetailTests : BunitContext
{
    [Fact] //Tests which are always true. They test invariant conditions.
    public void Render_WhenEnergyExists_DisplaysDetailsAndTiles()
    {
        // Arrange
        var energy = CreateEnergy("solar", "Solaire");
        ConfigureApi(energy, [energy, CreateEnergy("wind", "Éolien")]);

        // Act
        var cut = Render<EnergyDetail>(parameters => parameters
            .Add(parameter => parameter.EnergyId, "solar"));

        // Assert
        Assert.Contains("Solaire", cut.Markup);
        Assert.Contains(energy.ProductionKwh.ToString("N0"), cut.Markup);
        Assert.Contains(energy.SharePercentage.ToString("N1"), cut.Markup);
        Assert.Contains("Production solaire", cut.Markup);
        Assert.Contains("btn-primary shadow", cut.Markup);
        Assert.Contains("/ner/wind", cut.Markup);
        Assert.NotEmpty(cut.FindComponents<PageTitle>());
        Assert.Equal("Solaire", cut.Find("h1").TextContent);
    }

    [Fact] //Tests which are always true. They test invariant conditions.
    public void Render_WhenEnergyDoesNotExist_DisplaysNotFoundMessage()
    {
        // Arrange
        ConfigureApi(null, [CreateEnergy("wind", "Éolien")]);

        // Act
        var cut = Render<EnergyDetail>(parameters => parameters
            .Add(parameter => parameter.EnergyId, "missing"));

        // Assert
        Assert.Contains("Énergie « missing » introuvable.", cut.Markup);
        Assert.DoesNotContain("Chargement des informations", cut.Markup);
        Assert.Equal("missing", cut.Find("h1").TextContent);
    }

    [Fact] //Tests which are always true. They test invariant conditions.
    public void Render_WhenApiFails_DisplaysConnectionError()
    {
        // Arrange
        ConfigureApiException(new HttpRequestException("serveur indisponible"));

        // Act
        var cut = Render<EnergyDetail>(parameters => parameters
            .Add(parameter => parameter.EnergyId, "solar"));

        // Assert
        Assert.Contains("WebAPI injoignable : serveur indisponible", cut.Markup);
        Assert.Contains("role=\"alert\"", cut.Markup);
    }

    [Fact] //Tests which are always true. They test invariant conditions.
    public void Render_WhileApiIsLoading_DisplaysLoadingSpinner()
    {
        // Arrange
        var pendingResponse = new TaskCompletionSource<HttpResponseMessage>();
        var handler = new Mock<HttpMessageHandler>(MockBehavior.Strict);
        handler
            .Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .Returns((HttpRequestMessage _, CancellationToken _) => pendingResponse.Task);
        ConfigureApi(handler);

        // Act
        var cut = Render<EnergyDetail>(parameters => parameters
            .Add(parameter => parameter.EnergyId, "solar"));

        // Assert
        Assert.Contains("Chargement des informations...", cut.Markup);

        pendingResponse.SetResult(JsonResponse(new List<EnergyType>()));
    }

    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task SetParameters_WhenAllEnergiesAreAlreadyLoaded_ReusesTheTilesData()
    {
        // Arrange
        var first = CreateEnergy("solar", "Solaire");
        var second = CreateEnergy("wind", "Éolien");
        var requests = new List<string>();
        var handler = CreateHandler(
            request =>
            {
                requests.Add(request.RequestUri!.PathAndQuery);
                return request.RequestUri.PathAndQuery switch
                {
                    "/api/renewableenergy" => JsonResponse(new List<EnergyType> { first, second }),
                    "/api/renewableenergy/solar" => JsonResponse(first),
                    "/api/renewableenergy/wind" => JsonResponse(second),
                    _ => new HttpResponseMessage(HttpStatusCode.NotFound)
                };
            });
        ConfigureApi(handler);

        // Act
        var cut = Render<EnergyDetail>(parameters => parameters
            .Add(parameter => parameter.EnergyId, "solar"));

        typeof(EnergyDetail).GetProperty(nameof(EnergyDetail.EnergyId))!.SetValue(cut.Instance, "wind");
        var lifecycle = typeof(EnergyDetail).GetMethod(
            "OnParametersSetAsync",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        await ((Task)lifecycle!.Invoke(cut.Instance, null)!);

        // Assert
        Assert.Equal(1, requests.Count(request => request == "/api/renewableenergy"));
        Assert.Contains("/api/renewableenergy/wind", requests);
    }

    // Fixture : configure l’environnement API du composant avec des données prédéfinies.
    private void ConfigureApi(EnergyType? current, List<EnergyType> all)
    {
        var handler = CreateHandler(request => request.RequestUri!.PathAndQuery switch
        {
            "/api/renewableenergy" => JsonResponse(all),
            _ when current is not null => JsonResponse(current),
            _ => new HttpResponseMessage(HttpStatusCode.NotFound)
        });
        ConfigureApi(handler);
    }

    // Stub : configure l’environnement API pour lever une exception prédéfinie.
    private void ConfigureApiException(Exception exception)
    {
        ConfigureApi(CreateHandler(_ => throw exception));
    }

    // SUT Factory : configure la dépendance HTTP utilisée par le composant testé.
    private void ConfigureApi(Mock<HttpMessageHandler> handler)
    {
        var http = new HttpClient(handler.Object)
        {
            BaseAddress = new Uri("https://localhost/")
        };
        Services.AddSingleton(new EnergyApi(http));
    }

    // Mock/Stub Factory : configure le mock HTTP avec une réponse prédéfinie.
    private static Mock<HttpMessageHandler> CreateHandler(
        Func<HttpRequestMessage, HttpResponseMessage> responseFactory)
    {
        var handler = new Mock<HttpMessageHandler>(MockBehavior.Strict);
        handler
            .Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .Returns((HttpRequestMessage request, CancellationToken _) =>
                Task.FromResult(responseFactory(request)));
        return handler;
    }

    private static HttpResponseMessage JsonResponse<T>(T value) =>
        new(HttpStatusCode.OK)
        {
            Content = JsonContent.Create(value)
        };

    // Fixture : génère un type d’énergie pour les tests.
    private static EnergyType CreateEnergy(string id, string name) => new()
    {
        Id = id,
        Name = name,
        ProductionKwh = 1234,
        SharePercentage = 42.5f,
        Description = "Production solaire"
    };
}
