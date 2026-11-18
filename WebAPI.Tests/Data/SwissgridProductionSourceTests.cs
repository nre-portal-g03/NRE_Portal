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
        var source = CreateSource(csv);

        var result = await source.GetAnnualSummariesAsync();

        Assert.Equal(10, result.Count);
        Assert.Equal(2015, result[0].Year);
        Assert.Equal(2024, result[^1].Year);
        Assert.Equal(11_000_000, result[^1].ProductionKwh);
    }

    [Fact]
    public async Task GetAnnualProductionByEnergyTypeAsync_MapsKnownCarriersAndSkipsTheOthers()
    {
        var csv = "Datum,Energietraeger,Produktion_GWh\n"
            + "2025-01-01,Photovoltaik,1\n2025-02-01,Photovoltaik,2\n"
            + "2025-01-01,Wind,3\n2025-01-01,Flusskraft,4\n2025-01-01,Thermische,5\n"
            + "2025-01-01,Kernkraft,900\n2025-01-01,Speicherkraft,800\n"
            + "2024-01-01,Photovoltaik,6\n";
        var source = CreateSource(csv);

        var result = await source.GetAnnualProductionByEnergyTypeAsync();

        Assert.Equal(5, result.Count);
        Assert.Equal(3_000_000, result.Single(row => row.Year == 2025 && row.EnergyTypeId == "pv").ProductionKwh);
        Assert.Equal(6_000_000, result.Single(row => row.Year == 2024 && row.EnergyTypeId == "pv").ProductionKwh);
        Assert.Equal(3_000_000, result.Single(row => row.Year == 2025 && row.EnergyTypeId == "eolien").ProductionKwh);
        Assert.Equal(4_000_000, result.Single(row => row.Year == 2025 && row.EnergyTypeId == "hydro").ProductionKwh);
        Assert.Equal(5_000_000, result.Single(row => row.Year == 2025 && row.EnergyTypeId == "biogaz").ProductionKwh);
    }

    private static SwissgridProductionSource CreateSource(string csv)
    {
        var handler = new Mock<HttpMessageHandler>();
        handler.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(csv)
            });

        return new(new HttpClient(handler.Object)
        {
            BaseAddress = new Uri("https://localhost/")
        });
    }
}
