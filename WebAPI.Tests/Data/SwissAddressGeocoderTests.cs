using System.Net;
using System.Net.Http.Json;
using Moq;
using Moq.Protected;
using WebAPI.Data;

// ============================================================================
// TEST DOUBLES — RÉFÉRENCE
// ============================================================================
// 1. Dummy : Object passed around but never used (fills parameter lists).
// 2. Fake  : Working but simplified implementation, not for production (e.g., in-memory DB).
// 3. Stub  : Provides predetermined answers to method calls (controls indirect inputs).
// 4. Mock  : Verifies interactions and call expectations (fails test if expectations aren't met).
// 5. Spy   : Stub variation that records call details to inspect how the object was used.
// ============================================================================

namespace WebAPI.Tests.Data;

/// <summary>Vérifie le client de géocodage suisse.</summary>
public sealed class SwissAddressGeocoderTests
{
    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task FindAsync_WhenAddressMatches_ReturnsCoordinatesAndBuildsEncodedRequest()
    {
        // Arrange
        Uri? requestUri = null;
        var handler = CreateHandler(new
        {
            results = new[]
            {
                new
                {
                    attrs = new
                    {
                        detail = "Rue de l'Église 12, 1000 Lausanne",
                        lat = 46.5197,
                        lon = 6.6323
                    }
                }
            }
        }, request => requestUri = request.RequestUri);
        var geocoder = CreateGeocoder(handler);

        // Act
        var result = await geocoder.FindAsync("Rue de l'Eglise", "12", "1000", "Lausanne");

        // Assert
        Assert.Equal((46.5197, 6.6323), result);
        Assert.NotNull(requestUri);
        Assert.Contains("searchText=Rue%20de%20l%27Eglise%2012%201000%20Lausanne", requestUri.Query);
        Assert.Contains("type=locations", requestUri.Query);
    }

    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task FindAsync_WhenNoResultMatches_ReturnsNull()
    {
        // Arrange
        var handler = CreateHandler(new
        {
            results = new[]
            {
                new
                {
                    attrs = new
                    {
                        detail = "Avenue différente 12, 1000 Lausanne",
                        lat = 46.5197,
                        lon = 6.6323
                    }
                }
            }
        });
        var geocoder = CreateGeocoder(handler);

        // Act
        var result = await geocoder.FindAsync("Rue du Lac", "10", "1000", "Lausanne");

        // Assert
        Assert.Null(result);
    }

    /// <summary>Rejette les résultats dont le code postal, le numéro ou la longitude ne correspond pas.</summary>
    [Theory]
    [InlineData("Rue du Lac 10, 19500 Lausanne", 6.6323)]
    [InlineData("Rue du Lac 120, 1950 Lausanne", 6.6323)]
    [InlineData("Rue du Lac 10, 1950 Lausanne", 180.1)]
    public async Task FindAsync_WhenOneUncoveredConditionFails_ReturnsNull(string detail, double longitude)
    {
        // Arrange
        var handler = CreateHandler(new
        {
            results = new[]
            {
                new
                {
                    attrs = new
                    {
                        detail,
                        lat = 46.5197,
                        lon = longitude
                    }
                }
            }
        });
        var geocoder = CreateGeocoder(handler);

        // Act
        var result = await geocoder.FindAsync("Rue du Lac", "10", "1950", "Lausanne");

        // Assert
        Assert.Null(result);
    }

    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task FindAsync_WhenCoordinatesAreInvalid_ReturnsNull()
    {
        // Arrange
        var handler = CreateHandler(new
        {
            results = new[]
            {
                new
                {
                    attrs = new
                    {
                        detail = "Rue du Lac 10, 1000 Lausanne",
                        lat = 91,
                        lon = 6.6323
                    }
                }
            }
        });
        var geocoder = CreateGeocoder(handler);

        // Act
        var result = await geocoder.FindAsync("Rue du Lac", "10", "1000", "Lausanne");

        // Assert
        Assert.Null(result);
    }

    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task FindAsync_WhenApiReturnsNoResults_ReturnsNull()
    {
        // Arrange
        var handler = CreateHandler(new { results = Array.Empty<object>() });
        var geocoder = CreateGeocoder(handler);

        // Act
        var result = await geocoder.FindAsync("Rue du Lac", "10", "1000", "Lausanne");

        // Assert
        Assert.Null(result);
    }

    // SUT Factory : construit le géocodeur testé avec son mock HTTP.
    private static SwissAddressGeocoder CreateGeocoder(Mock<HttpMessageHandler> handler) =>
        new(new HttpClient(handler.Object)
        {
            BaseAddress = new Uri("https://api.example.test/")
        });

    // Mock/Stub Factory : configure le mock HTTP avec une réponse prédéfinie.
    private static Mock<HttpMessageHandler> CreateHandler(object content, Action<HttpRequestMessage>? onRequest = null)
    {
        var handler = new Mock<HttpMessageHandler>(MockBehavior.Loose);
        handler
            .Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .Callback<HttpRequestMessage, CancellationToken>((request, _) => onRequest?.Invoke(request))
            .ReturnsAsync(() => new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = JsonContent.Create(content)
            });
        return handler;
    }
}
