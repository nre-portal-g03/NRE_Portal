using System.Net;
using System.Net.Http.Json;
using Moq;
using Moq.Protected;
using WebAPI.Data;

namespace WebAPI.Tests.Data;

/// <summary>Vérifie le client de géocodage suisse.</summary>
public sealed class SwissAddressGeocoderTests
{
    [Fact]
    public async Task FindAsync_WhenAddressMatches_ReturnsCoordinatesAndBuildsEncodedRequest()
    {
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

        var result = await geocoder.FindAsync("Rue de l'Eglise", "12", "1000", "Lausanne");

        Assert.Equal((46.5197, 6.6323), result);
        Assert.NotNull(requestUri);
        Assert.Contains("searchText=Rue%20de%20l%27Eglise%2012%201000%20Lausanne", requestUri.Query);
        Assert.Contains("type=locations", requestUri.Query);
    }

    [Fact]
    public async Task FindAsync_WhenNoResultMatches_ReturnsNull()
    {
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

        var result = await geocoder.FindAsync("Rue du Lac", "10", "1000", "Lausanne");

        Assert.Null(result);
    }

    [Fact]
    public async Task FindAsync_WhenCoordinatesAreInvalid_ReturnsNull()
    {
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

        var result = await geocoder.FindAsync("Rue du Lac", "10", "1000", "Lausanne");

        Assert.Null(result);
    }

    [Fact]
    public async Task FindAsync_WhenApiReturnsNoResults_ReturnsNull()
    {
        var handler = CreateHandler(new { results = Array.Empty<object>() });
        var geocoder = CreateGeocoder(handler);

        var result = await geocoder.FindAsync("Rue du Lac", "10", "1000", "Lausanne");

        Assert.Null(result);
    }

    private static SwissAddressGeocoder CreateGeocoder(Mock<HttpMessageHandler> handler) =>
        new(new HttpClient(handler.Object)
        {
            BaseAddress = new Uri("https://api.example.test/")
        });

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
