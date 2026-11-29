using System.Net;
using System.Net.Http.Json;
using BlazorApp.Models;
using BlazorApp.Services;
using Moq;
using Moq.Protected;

namespace BlazorApp.Tests.Services;

/// <summary>Vérifie le client HTTP des installations privées.</summary>
public sealed class InstallationApiTests
{
    [Fact]
    public async Task GetAllAsync_ReturnsInstallationsFromApi()
    {
        var expected = new List<Installation>
        {
            new() { Id = Guid.NewGuid(), Street = "Rue du Lac", Locality = "Lausanne" }
        };
        using var http = CreateHttpClient(HttpMethod.Get, HttpStatusCode.OK, expected);
        var api = new InstallationApi(http);

        var result = await api.GetAllAsync();

        Assert.Single(result);
        Assert.Equal(expected[0].Id, result[0].Id);
        Assert.Equal(expected[0].Street, result[0].Street);
    }

    [Fact]
    public async Task GetAllAsync_WhenApiReturnsNull_ReturnsEmptyList()
    {
        using var http = CreateHttpClient(HttpMethod.Get, HttpStatusCode.OK, null);
        var api = new InstallationApi(http);

        var result = await api.GetAllAsync();

        Assert.Empty(result);
    }

    [Fact]
    public async Task CreateAsync_WhenApiReturnsSuccess_ReturnsCreatedInstallation()
    {
        var expected = new Installation { Id = Guid.NewGuid(), Locality = "Lausanne" };
        using var http = CreateHttpClient(HttpMethod.Post, HttpStatusCode.Created, expected);
        var api = new InstallationApi(http);

        var result = await api.CreateAsync(CreateDraft());

        Assert.Equal(expected.Id, result.Id);
        Assert.Equal(expected.Locality, result.Locality);
    }

    [Fact]
    public async Task CreateAsync_WhenApiReturnsEmptySuccess_ThrowsEmptyResponseError()
    {
        using var http = CreateHttpClient(HttpMethod.Post, HttpStatusCode.Created, null);
        var api = new InstallationApi(http);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => api.CreateAsync(CreateDraft()));

        Assert.Equal("La réponse du serveur est vide.", exception.Message);
    }

    [Fact]
    public async Task CreateAsync_WhenApiReturnsValidationErrors_ThrowsFirstValidationError()
    {
        var problem = new
        {
            title = "Validation impossible",
            errors = new Dictionary<string, string[]> { ["Street"] = ["La rue est obligatoire."] }
        };
        using var http = CreateHttpClient(HttpMethod.Post, HttpStatusCode.BadRequest, problem);
        var api = new InstallationApi(http);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => api.CreateAsync(CreateDraft()));

        Assert.Equal("La rue est obligatoire.", exception.Message);
    }

    [Fact]
    public async Task CreateAsync_WhenApiReturnsProblemTitle_ThrowsTitle()
    {
        var problem = new { title = "Installation refusée" };
        using var http = CreateHttpClient(HttpMethod.Post, HttpStatusCode.Conflict, problem);
        var api = new InstallationApi(http);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => api.CreateAsync(CreateDraft()));

        Assert.Equal("Installation refusée", exception.Message);
    }

    [Fact]
    public async Task CreateAsync_WhenApiReturnsNoProblemDetails_ThrowsDefaultMessage()
    {
        using var http = CreateHttpClient(HttpMethod.Post, HttpStatusCode.BadRequest, null);
        var api = new InstallationApi(http);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => api.CreateAsync(CreateDraft()));

        Assert.Equal("L'installation n'a pas pu être enregistrée.", exception.Message);
    }

    private static InstallationDraft CreateDraft() => new()
    {
        Street = "Rue du Lac",
        HouseNumber = "10",
        PostalCode = "1000",
        Locality = "Lausanne",
        EnergyTypeId = "solar",
        OrientationDegrees = 180,
        SlopeDegrees = 30,
        LengthMeters = 5,
        WidthMeters = 3
    };

    private static HttpClient CreateHttpClient(HttpMethod method, HttpStatusCode statusCode, object? content)
    {
        var handler = new Mock<HttpMessageHandler>(MockBehavior.Loose);
        handler
            .Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.Is<HttpRequestMessage>(request =>
                request.Method == method && request.RequestUri!.PathAndQuery == "/api/installations"),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(() =>
            {
                var response = new HttpResponseMessage(statusCode)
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
