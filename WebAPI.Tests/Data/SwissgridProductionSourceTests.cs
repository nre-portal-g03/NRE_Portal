using System.Net;
using Moq;
using Moq.Protected;
using WebAPI.Data;

namespace WebAPI.Tests.Data;

/// <summary>Vérifie l’agrégation des données de production Swissgrid.</summary>
public sealed class SwissgridProductionSourceTests
{
    [Fact]
    public async Task GetAnnualSummariesAsync_ReturnsTenMostRecentYears()
    {
        var rows = Enumerable.Range(2014, 11)
            .Select(year => $"{year}-01-01,Photovoltaik,{year - 2013}");
        var csv = "Datum,Energietraeger,Produktion_GWh\n" + string.Join("\n", rows);
        var handler = new Mock<HttpMessageHandler>();
        handler.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(csv)
            });
        using var http = new HttpClient(handler.Object)
        {
            BaseAddress = new Uri("https://localhost/")
        };
        var source = new SwissgridProductionSource(http);

        var result = await source.GetAnnualSummariesAsync();

        Assert.Equal(10, result.Count);
        Assert.Equal(2015, result[0].Year);
        Assert.Equal(2024, result[^1].Year);
        Assert.Equal(11_000_000, result[^1].ProductionKwh);
    }
}
