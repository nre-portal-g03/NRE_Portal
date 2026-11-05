using System.IO.Compression;
using System.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Moq;
using Moq.Protected;
using WebAPI.Controllers;
using WebAPI.Data;

namespace WebAPI.Tests.Controllers;

/// <summary>Vérifie le contrôleur des installations fédérales.</summary>
public sealed class FederalInstallationsControllerTests
{
    [Fact]
    public async Task GetAll_WhenSourceSucceeds_ReturnsInstallations()
    {
        await using var db = CreateDbContext();
        var handler = CreateHandler(CreateArchive());
        var controller = CreateController(db, handler);

        var result = await controller.GetAll(CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var installations = Assert.IsAssignableFrom<IEnumerable<WebAPI.Models.FederalInstallation>>(ok.Value);
        var installation = Assert.Single(installations);
        Assert.Equal("plant-1", installation.Id);
        Assert.Equal("pv", installation.EnergyTypeId);
        Assert.Equal("Photovoltaïque", installation.EnergyTypeName);
    }

    [Fact]
    public async Task GetAll_WhenCalledTwice_UsesCachedInstallations()
    {
        await using var db = CreateDbContext();
        var handler = CreateHandler(CreateArchive());
        var controller = CreateController(db, handler);

        await controller.GetAll(CancellationToken.None);
        await controller.GetAll(CancellationToken.None);

        handler.Protected().Verify("SendAsync", Times.Once(), ItExpr.IsAny<HttpRequestMessage>(),
            ItExpr.IsAny<CancellationToken>());
    }

    [Fact]
    public async Task GetAll_WhenSourceRequestFails_ReturnsServiceUnavailable()
    {
        await using var db = CreateDbContext();
        var handler = CreateHandler(new HttpRequestException());
        var controller = CreateController(db, handler);

        var result = await controller.GetAll(CancellationToken.None);

        var problem = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status503ServiceUnavailable, problem.StatusCode);
    }

    [Fact]
    public async Task GetAll_WhenSourceTimesOut_ReturnsServiceUnavailable()
    {
        await using var db = CreateDbContext();
        var handler = CreateHandler(new TaskCanceledException());
        var controller = CreateController(db, handler);

        var result = await controller.GetAll(CancellationToken.None);

        var problem = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status503ServiceUnavailable, problem.StatusCode);
    }

    [Fact]
    public async Task GetAll_WhenSourceArchiveIsInvalid_ReturnsBadGateway()
    {
        await using var db = CreateDbContext();
        var handler = CreateHandler([1, 2, 3]);
        var controller = CreateController(db, handler);

        var result = await controller.GetAll(CancellationToken.None);

        var problem = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status502BadGateway, problem.StatusCode);
    }

    private static FederalInstallationsController CreateController(
        NreDbContext db, Mock<HttpMessageHandler> handler)
    {
        var http = new HttpClient(handler.Object)
        {
            BaseAddress = new Uri("https://localhost/")
        };
        return new FederalInstallationsController(
            new FederalInstallationSource(http), new EnergyStore(db), new MemoryCache(new MemoryCacheOptions()));
    }

    private static Mock<HttpMessageHandler> CreateHandler(byte[] archive)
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
        return handler;
    }

    private static Mock<HttpMessageHandler> CreateHandler(Exception exception)
    {
        var handler = new Mock<HttpMessageHandler>(MockBehavior.Loose);
        handler
            .Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ThrowsAsync(exception);
        return handler;
    }

    private static byte[] CreateArchive()
    {
        using var output = new MemoryStream();
        using (var archive = new ZipArchive(output, ZipArchiveMode.Create, true))
        {
            var entry = archive.CreateEntry("ElectricityProductionPlant.csv");
            using var writer = new StreamWriter(entry.Open());
            writer.WriteLine("xtf_id,Address,PostCode,Municipality,Canton,BeginningOfOperation,TotalPower,SubCategory,_x,_y");
            writer.WriteLine("plant-1,Rue du Lac 10,1000,Lausanne,VS,2020-05-01,12.5,subcat_2,2600000,1200000");
            writer.Flush();
        }

        return output.ToArray();
    }

    private static NreDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<NreDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var db = new NreDbContext(options);
        db.Database.EnsureCreated();
        return db;
    }
}
