using System.Net;
using System.Net.Http.Json;
using BlazorApp.Models;
using BlazorApp.Services;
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

namespace BlazorApp.Tests.Services;

/// <summary>Vérifie le client HTTP des types d’énergie.</summary>
public sealed class EnergyApiTests
{
    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task GetAllAsync_ReturnsEnergiesFromApi()
    {
        // Arrange
        var expected = new List<EnergyType>
        {
            new() { Id = "solar", Name = "Solaire" },
            new() { Id = "wind", Name = "Éolien" }
        };
        using var http = CreateHttpClient(HttpStatusCode.OK, expected, "api/renewableenergy");
        var api = new EnergyApi(http);

        // Act
        var result = await api.GetAllAsync();

        // Assert
        Assert.Equal(expected.Select(energy => energy.Id), result.Select(energy => energy.Id));
        Assert.Equal(expected.Select(energy => energy.Name), result.Select(energy => energy.Name));
    }

    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task GetAllAsync_WhenApiReturnsNull_ReturnsEmptyList()
    {
        // Arrange
        using var http = CreateHttpClient(HttpStatusCode.OK, (object?)null, "api/renewableenergy");
        var api = new EnergyApi(http);

        // Act
        var result = await api.GetAllAsync();

        // Assert
        Assert.Empty(result);
    }

    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task GetSummaryAsync_ReturnsAnnualIndicators()
    {
        // Arrange
        var expected = new AnnualEnergySummary
        {
            Year = 2026,
            ProductionKwh = 100,
            PowerKw = 25
        };
        using var http = CreateHttpClient(HttpStatusCode.OK, expected, "api/renewableenergy/summary?year=2026");
        var api = new EnergyApi(http);

        // Act
        var result = await api.GetSummaryAsync(2026);

        // Assert
        Assert.Equal(expected.Year, result.Year);
        Assert.Equal(expected.ProductionKwh, result.ProductionKwh);
        Assert.Equal(expected.PowerKw, result.PowerKw);
    }

    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task GetHistoryAsync_ReturnsAnnualIndicators()
    {
        // Arrange
        var expected = new List<AnnualEnergySummary>
        {
            new() { Year = 2023, ProductionKwh = 100, PowerKw = 10 },
            new() { Year = 2024, ProductionKwh = 120, PowerKw = 12 }
        };
        using var http = CreateHttpClient(HttpStatusCode.OK, expected, "api/renewableenergy/history");
        var api = new EnergyApi(http);

        // Act
        var result = await api.GetHistoryAsync();

        // Assert
        Assert.Equal(expected.Select(summary => summary.Year), result.Select(summary => summary.Year));
        Assert.Equal(expected.Select(summary => summary.ProductionKwh), result.Select(summary => summary.ProductionKwh));
        Assert.Equal(expected.Select(summary => summary.PowerKw), result.Select(summary => summary.PowerKw));
    }

    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task GetComparisonAsync_WhenYearIsAbsent_RequestsRouteWithoutQuery()
    {
        // Arrange
        var expected = new List<EnergyComparison>
        {
            new()
            {
                EnergyTypeId = "pv",
                EnergyTypeName = "Photovoltaïque",
                Year = 2026,
                ProductionKwh = 120,
                PreviousYear = 2025,
                PreviousProductionKwh = 100
            }
        };
        using var http = CreateHttpClient(HttpStatusCode.OK, expected, "api/renewableenergy/comparison");
        var api = new EnergyApi(http);

        // Act
        var result = await api.GetComparisonAsync();

        // Assert
        var comparison = Assert.Single(result);
        Assert.Equal("Photovoltaïque", comparison.EnergyTypeName);
        Assert.Equal(2026, comparison.Year);
        Assert.Equal(120, comparison.ProductionKwh);
        Assert.Equal(2025, comparison.PreviousYear);
        Assert.Equal(100, comparison.PreviousProductionKwh);
    }

    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task GetComparisonAsync_WhenYearIsProvided_AddsItToTheQuery()
    {
        // Arrange
        using var http = CreateHttpClient(HttpStatusCode.OK, new List<EnergyComparison>(),
            "api/renewableenergy/comparison?year=2024");
        var api = new EnergyApi(http);

        // Act
        var result = await api.GetComparisonAsync(2024);

        // Assert
        Assert.Empty(result);
    }

    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task GetComparisonAsync_WhenApiReturnsNull_ReturnsEmptyList()
    {
        // Arrange
        using var http = CreateHttpClient(HttpStatusCode.OK, (object?)null, "api/renewableenergy/comparison");
        var api = new EnergyApi(http);

        // Act
        var result = await api.GetComparisonAsync();

        // Assert
        Assert.Empty(result);
    }

    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task GetAsync_ReturnsEnergyWhenApiReturnsSuccess()
    {
        // Arrange
        var expected = new EnergyType { Id = "solar", Name = "Solaire" };
        using var http = CreateHttpClient(HttpStatusCode.OK, expected, "api/renewableenergy/my%20energy");
        var api = new EnergyApi(http);

        // Act
        var result = await api.GetAsync("my energy");

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expected.Id, result.Id);
        Assert.Equal(expected.Name, result.Name);
    }

    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task GetAsync_WhenApiReturnsFailure_ReturnsNull()
    {
        // Arrange
        using var http = CreateHttpClient(HttpStatusCode.NotFound, (object?)null, "api/renewableenergy/missing");
        var api = new EnergyApi(http);

        // Act
        var result = await api.GetAsync("missing");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetAsync_WhenSuccessfulResponseContainsNoEnergy_ReturnsNull()
    {
        // Arrange
        using var http = CreateHttpClient(HttpStatusCode.OK, (object?)null, "api/renewableenergy/empty");
        var api = new EnergyApi(http);

        // Act
        var result = await api.GetAsync("empty");

        // Assert
        Assert.Null(result);
    }

    // Mock/Stub Factory : configure le mock HTTP avec une réponse prédéfinie.
    private static HttpClient CreateHttpClient(HttpStatusCode statusCode, object? content, string expectedPath)
    {
        var handler = new Mock<HttpMessageHandler>(MockBehavior.Loose);
        handler
            .Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.Is<HttpRequestMessage>(request =>
                request.Method == HttpMethod.Get && request.RequestUri!.PathAndQuery == $"/{expectedPath}"),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(() =>
            {
                var response = new HttpResponseMessage(statusCode);
                if (content is not null)
                {
                    response.Content = JsonContent.Create(content);
                }
                else if ((int)statusCode is >= 200 and < 300)
                {
                    response.Content = new StringContent("null", System.Text.Encoding.UTF8, "application/json");
                }

                return response;
            });

        return new HttpClient(handler.Object)
        {
            BaseAddress = new Uri("https://localhost/")
        };
    }
}
