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

namespace BlazorApp.Tests.Components.Pages;

/// <summary>Vérifie les états de rendu de la page de détail d'une énergie.</summary>
public sealed class EnergyDetailTests : BunitContext
{
    [Fact]
    public void Render_WhenEnergyExists_DisplaysDetailsAndTiles()
    {
        var energy = CreateEnergy("solar", "Solaire");
        ConfigureApi(energy, [energy, CreateEnergy("wind", "Éolien")]);

        var cut = Render<EnergyDetail>(parameters => parameters
            .Add(parameter => parameter.EnergyId, "solar"));

        Assert.Contains("Solaire", cut.Markup);
        Assert.Contains(energy.ProductionKwh.ToString("N0"), cut.Markup);
        Assert.Contains(energy.SharePercentage.ToString("N1"), cut.Markup);
        Assert.Contains("Production solaire", cut.Markup);
        Assert.Contains("btn-primary shadow", cut.Markup);
        Assert.Contains("/ner/wind", cut.Markup);
        Assert.NotEmpty(cut.FindComponents<PageTitle>());
        Assert.Equal("Solaire", cut.Find("h1").TextContent);
    }

    [Fact]
    public void Render_WhenEnergyDoesNotExist_DisplaysNotFoundMessage()
    {
        ConfigureApi(null, [CreateEnergy("wind", "Éolien")]);

        var cut = Render<EnergyDetail>(parameters => parameters
            .Add(parameter => parameter.EnergyId, "missing"));

        Assert.Contains("Énergie « missing » introuvable.", cut.Markup);
        Assert.DoesNotContain("Chargement des informations", cut.Markup);
        Assert.Equal("missing", cut.Find("h1").TextContent);
    }

    [Fact]
    public void Render_WhenApiFails_DisplaysConnectionError()
    {
        ConfigureApiException(new HttpRequestException("serveur indisponible"));

        var cut = Render<EnergyDetail>(parameters => parameters
            .Add(parameter => parameter.EnergyId, "solar"));

        Assert.Contains("WebAPI injoignable : serveur indisponible", cut.Markup);
        Assert.Contains("role=\"alert\"", cut.Markup);
    }

    [Fact]
    public void Render_WhileApiIsLoading_DisplaysLoadingSpinner()
    {
        var pendingResponse = new TaskCompletionSource<HttpResponseMessage>();
        var handler = new Mock<HttpMessageHandler>(MockBehavior.Strict);
        handler
            .Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .Returns((HttpRequestMessage _, CancellationToken _) => pendingResponse.Task);
        ConfigureApi(handler);

        var cut = Render<EnergyDetail>(parameters => parameters
            .Add(parameter => parameter.EnergyId, "solar"));

        Assert.Contains("Chargement des informations...", cut.Markup);

        pendingResponse.SetResult(JsonResponse(new List<EnergyType>()));
    }

    [Fact]
    public async Task SetParameters_WhenAllEnergiesAreAlreadyLoaded_ReusesTheTilesData()
    {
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

        var cut = Render<EnergyDetail>(parameters => parameters
            .Add(parameter => parameter.EnergyId, "solar"));

        typeof(EnergyDetail).GetProperty(nameof(EnergyDetail.EnergyId))!.SetValue(cut.Instance, "wind");
        var lifecycle = typeof(EnergyDetail).GetMethod(
            "OnParametersSetAsync",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        await ((Task)lifecycle!.Invoke(cut.Instance, null)!);

        Assert.Equal(1, requests.Count(request => request == "/api/renewableenergy"));
        Assert.Contains("/api/renewableenergy/wind", requests);
    }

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

    private void ConfigureApiException(Exception exception)
    {
        ConfigureApi(CreateHandler(_ => throw exception));
    }

    private void ConfigureApi(Mock<HttpMessageHandler> handler)
    {
        var http = new HttpClient(handler.Object)
        {
            BaseAddress = new Uri("https://localhost/")
        };
        Services.AddSingleton(new EnergyApi(http));
    }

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

    private static EnergyType CreateEnergy(string id, string name) => new()
    {
        Id = id,
        Name = name,
        ProductionKwh = 1234,
        SharePercentage = 42.5f,
        Description = "Production solaire"
    };
}
