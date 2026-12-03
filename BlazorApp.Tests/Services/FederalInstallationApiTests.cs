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

/// <summary>Vérifie le client HTTP du registre fédéral.</summary>
public sealed class FederalInstallationApiTests
{
    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task GetAllAsync_ReturnsInstallationsFromApi()
    {
        // Arrange
        var expected = new List<FederalInstallation>
        {
            new() { Id = "installation-1", Locality = "Lausanne", PowerKw = 12.5 },
            new() { Id = "installation-2", Locality = "Bern", PowerKw = 8.25 }
        };
        using var http = CreateHttpClient(expected);
        var api = new FederalInstallationApi(http);

        // Act
        var result = await api.GetAllAsync();

        // Assert
        Assert.Equal(expected.Select(installation => installation.Id), result.Select(installation => installation.Id));
        Assert.Equal(expected.Select(installation => installation.Locality), result.Select(installation => installation.Locality));
        Assert.Equal(expected.Select(installation => installation.PowerKw), result.Select(installation => installation.PowerKw));
    }

    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task GetAllAsync_WhenApiReturnsNull_ReturnsEmptyList()
    {
        // Arrange
        using var http = CreateHttpClient(null);
        var api = new FederalInstallationApi(http);

        // Act
        var result = await api.GetAllAsync();

        // Assert
        Assert.Empty(result);
    }

    // Mock/Stub Factory : configure le mock HTTP avec une réponse prédéfinie.
    private static HttpClient CreateHttpClient(object? content)
    {
        var handler = new Mock<HttpMessageHandler>(MockBehavior.Loose);
        handler
            .Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.Is<HttpRequestMessage>(request =>
                request.Method == HttpMethod.Get && request.RequestUri!.PathAndQuery == "/api/federal-installations"),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(() =>
            {
                var response = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = content is null
                        ? new StringContent("null", System.Text.Encoding.UTF8, "application/json")
                        : JsonContent.Create(content)
                };
                return response;
            });

        return new HttpClient(handler.Object)
        {
            BaseAddress = new Uri("https://localhost/")
        };
    }
}
