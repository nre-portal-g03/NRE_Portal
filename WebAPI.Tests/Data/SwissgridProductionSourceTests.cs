using System.Net;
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

/// <summary>Vérifie l’agrégation des données de production Swissgrid.</summary>
public sealed class SwissgridProductionSourceTests
{
    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task GetAnnualSummariesAsync_ReturnsTenMostRecentYears()
    {
        // Arrange
        var rows = Enumerable.Range(2014, 11)
            .Select(year => $"{year}-01-01,Photovoltaik,{year - 2013}");
        var csv = "Datum,Energietraeger,Produktion_GWh\n" + string.Join("\n", rows);
        var source = CreateSource(csv);

        // Act
        var result = await source.GetAnnualSummariesAsync();

        // Assert
        Assert.Equal(10, result.Count);
        Assert.Equal(2015, result[0].Year);
        Assert.Equal(2024, result[^1].Year);
        Assert.Equal(11_000_000, result[^1].ProductionKwh);
    }

    [Fact] //Tests which are always true. They test invariant conditions.
    public async Task GetAnnualProductionByEnergyTypeAsync_MapsKnownCarriersAndSkipsTheOthers()
    {
        // Arrange
        var csv = "Datum,Energietraeger,Produktion_GWh\n"
            + "2025-01-01,Photovoltaik,1\n2025-02-01,Photovoltaik,2\n"
            + "2025-01-01,Wind,3\n2025-01-01,Flusskraft,4\n2025-01-01,Thermische,5\n"
            + "2025-01-01,Kernkraft,900\n2025-01-01,Speicherkraft,800\n"
            + "2024-01-01,Photovoltaik,6\n";
        var source = CreateSource(csv);

        // Act
        var result = await source.GetAnnualProductionByEnergyTypeAsync();

        // Assert
        Assert.Equal(5, result.Count);
        Assert.Equal(3_000_000, result.Single(row => row.Year == 2025 && row.EnergyTypeId == "pv").ProductionKwh);
        Assert.Equal(6_000_000, result.Single(row => row.Year == 2024 && row.EnergyTypeId == "pv").ProductionKwh);
        Assert.Equal(3_000_000, result.Single(row => row.Year == 2025 && row.EnergyTypeId == "eolien").ProductionKwh);
        Assert.Equal(4_000_000, result.Single(row => row.Year == 2025 && row.EnergyTypeId == "hydro").ProductionKwh);
        Assert.Equal(5_000_000, result.Single(row => row.Year == 2025 && row.EnergyTypeId == "biogaz").ProductionKwh);
    }

    [Fact]
    public async Task GetAnnualSummariesAsync_IncludesOnlyExplicitlyMappedCarriers()
    {
        // Arrange
        var csv = "Datum,Energietraeger,Produktion_GWh\n"
            + "2025-01-01,Photovoltaik,1\n2025-01-01,Wind,2\n"
            + "2025-01-01,Flusskraft,3\n2025-01-01,Thermische,4\n"
            + "2025-01-01,Kernkraft,100\n2025-01-01,Speicherkraft,200\n";
        var source = CreateSource(csv);

        // Act
        var result = await source.GetAnnualSummariesAsync();

        // Assert
        var summary = Assert.Single(result);
        Assert.Equal(2025, summary.Year);
        Assert.Equal(10_000_000, summary.ProductionKwh);
    }

    [Fact]
    public async Task GetAnnualSummariesAsync_IgnoresNegativeProductionValues()
    {
        // Arrange
        var csv = "Datum,Energietraeger,Produktion_GWh\n2025-01-01,Photovoltaik,-1\n";
        var source = CreateSource(csv);

        // Act
        var result = await source.GetAnnualSummariesAsync();

        // Assert
        Assert.Empty(result);
    }

    /// <summary>Ignore une ligne CSV lorsque le nombre de colonnes, la date ou la production est invalide.</summary>
    [Theory]
    [InlineData("2025-01-01,Photovoltaik")]
    [InlineData("01.01.2025,Photovoltaik,5")]
    [InlineData("2025-01-01,Photovoltaik,abc")]
    public async Task GetAnnualSummariesAsync_WhenRowIsInvalid_ReturnsEmpty(string row)
    {
        // Arrange
        var csv = $"Datum,Energietraeger,Produktion_GWh\n{row}";
        var source = CreateSource(csv);

        // Act
        var result = await source.GetAnnualSummariesAsync();

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetAnnualSummariesAsync_UsesLeapYearHoursForAveragePower()
    {
        // Arrange
        var csv = "Datum,Energietraeger,Produktion_GWh\n2024-01-01,Photovoltaik,8.784\n";
        var source = CreateSource(csv);

        // Act
        var result = await source.GetAnnualSummariesAsync();

        // Assert
        var summary = Assert.Single(result);
        Assert.Equal(1_000, summary.PowerKw);
    }

    // Mock/Stub Factory : configure la source avec une réponse CSV prédéfinie.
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
