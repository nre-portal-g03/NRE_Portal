using System.Net;
using System.Net.Http.Json;
using BlazorApp.Models;
using BlazorApp.Services;
using Moq;
using Moq.Protected;

namespace BlazorApp.Tests.Services;

/// <summary>Vérifie le client HTTP du registre fédéral.</summary>
public sealed class FederalInstallationApiTests
{
    [Fact]
    public async Task GetAllAsync_ReturnsInstallationsFromApi()
    {
        var expected = new List<FederalInstallation>
        {
            new() { Id = "installation-1", Locality = "Lausanne", PowerKw = 12.5 },
            new() { Id = "installation-2", Locality = "Bern", PowerKw = 8.25 }
        };
        using var http = CreateHttpClient(expected);
        var api = new FederalInstallationApi(http);

        var result = await api.GetAllAsync();

        Assert.Equal(expected.Select(installation => installation.Id), result.Select(installation => installation.Id));
        Assert.Equal(expected.Select(installation => installation.Locality), result.Select(installation => installation.Locality));
        Assert.Equal(expected.Select(installation => installation.PowerKw), result.Select(installation => installation.PowerKw));
    }

    [Fact]
    public async Task GetAllAsync_WhenApiReturnsNull_ReturnsEmptyList()
    {
        using var http = CreateHttpClient(null);
        var api = new FederalInstallationApi(http);

        var result = await api.GetAllAsync();

        Assert.Empty(result);
    }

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
