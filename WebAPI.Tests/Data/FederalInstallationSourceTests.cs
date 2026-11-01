using System.IO.Compression;
using System.Net;
using Moq;
using Moq.Protected;
using WebAPI.Data;
using WebAPI.Models;

namespace WebAPI.Tests.Data;

/// <summary>Vérifie le parsing de la source OFEN.</summary>
public sealed class FederalInstallationSourceTests
{
    private static readonly IReadOnlyList<EnergyType> Energies =
    [
        new() { Id = "pv", Name = "Photovoltaïque" },
        new() { Id = "hydro", Name = "Hydraulique" }
    ];

    [Fact]
    public async Task DownloadAsync_ParsesValidInstallation()
    {
        var csv = Header + "plant-1,Rue du Lac 10,1000,Lausanne,VS,2020-05-01,12.5,subcat_2,2600000,1200000\n";
        var source = CreateSource(CreateArchive(csv));

        var result = await source.DownloadAsync(Energies);

        var installation = Assert.Single(result);
        Assert.Equal("plant-1", installation.Id);
        Assert.Equal("Rue du Lac 10", installation.Address);
        Assert.Equal("pv", installation.EnergyTypeId);
        Assert.Equal("Photovoltaïque", installation.EnergyTypeName);
        Assert.Equal(12.5, installation.PowerKw);
        Assert.Equal(new DateOnly(2020, 5, 1), installation.CommissioningDate);
    }

    [Fact]
    public async Task DownloadAsync_SkipsRowsThatDoNotMatchRequiredFilters()
    {
        var csv = Header
            + "wrong-canton,A,1000,Lausanne,VD,2020-01-01,1,subcat_2,2600000,1200000\n"
            + "wrong-type,B,1000,Lausanne,VS,2020-01-01,1,unknown,2600000,1200000\n"
            + "wrong-coordinates,C,1000,Lausanne,VS,2020-01-01,1,subcat_2,invalid,1200000\n"
            + "valid,D,1000,Lausanne,VS,invalid-date,invalid-power,subcat_1,2600000,1200000\n";
        var source = CreateSource(CreateArchive(csv));

        var result = await source.DownloadAsync(Energies);

        var installation = Assert.Single(result);
        Assert.Equal("valid", installation.Id);
        Assert.Equal(0, installation.PowerKw);
        Assert.Null(installation.CommissioningDate);
        Assert.Equal("hydro", installation.EnergyTypeId);
    }

    [Fact]
    public async Task DownloadAsync_WhenArchiveDoesNotContainPlantFile_ThrowsInvalidDataException()
    {
        var source = CreateSource(CreateArchive("other.csv", "content"));

        var exception = await Assert.ThrowsAsync<InvalidDataException>(() => source.DownloadAsync(Energies));

        Assert.Contains("ElectricityProductionPlant.csv", exception.Message);
    }

    [Fact]
    public async Task DownloadAsync_WhenColumnIsMissing_ThrowsInvalidDataException()
    {
        var source = CreateSource(CreateArchive("ElectricityProductionPlant.csv", "xtf_id,Address\nplant-1,Rue du Lac"));

        var exception = await Assert.ThrowsAsync<InvalidDataException>(() => source.DownloadAsync(Energies));

        Assert.Contains("PostCode", exception.Message);
    }

    [Fact]
    public async Task DownloadAsync_WhenPlantFileIsEmpty_ThrowsInvalidDataException()
    {
        var source = CreateSource(CreateArchive("ElectricityProductionPlant.csv", string.Empty));

        var exception = await Assert.ThrowsAsync<InvalidDataException>(() => source.DownloadAsync(Energies));

        Assert.Contains("ElectricityProductionPlant.csv est vide", exception.Message);
    }

    private const string Header = "xtf_id,Address,PostCode,Municipality,Canton,BeginningOfOperation,TotalPower,SubCategory,_x,_y\n";

    private static FederalInstallationSource CreateSource(byte[] archive)
    {
        var handler = new Mock<HttpMessageHandler>(MockBehavior.Loose);
        handler
            .Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(() => new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new ByteArrayContent(archive)
            });
        return new FederalInstallationSource(new HttpClient(handler.Object)
        {
            BaseAddress = new Uri("https://data.example.test/")
        });
    }

    private static byte[] CreateArchive(string csv)
        => CreateArchive("ElectricityProductionPlant.csv", csv);

    private static byte[] CreateArchive(string entryName, string content)
    {
        using var output = new MemoryStream();
        using (var archive = new ZipArchive(output, ZipArchiveMode.Create, true))
        {
            var entry = archive.CreateEntry(entryName);
            using var writer = new StreamWriter(entry.Open());
            writer.Write(content);
        }

        return output.ToArray();
    }
}
