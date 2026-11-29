using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using WebAPI.Data;
using WebAPI.Models;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/federal-installations")]
/// <summary>Expose les installations du registre fédéral de l’OFEN.</summary>
public sealed class FederalInstallationsController(
    FederalInstallationSource source, EnergyStore energies, IMemoryCache cache) : ControllerBase
{
    private const string CacheKey = "federal-installations";

    // Téléchargé au premier appel puis gardé en mémoire jusqu'au redémarrage de l'API.
    [HttpGet]
    /// <summary>Retourne les installations fédérales, mises en cache après le premier appel.</summary>
    /// <param name="cancellationToken">Jeton d’annulation de la requête HTTP.</param>
    /// <returns>La liste des installations ou une erreur HTTP adaptée.</returns>
    public async Task<ActionResult<IReadOnlyList<FederalInstallation>>> GetAll(CancellationToken cancellationToken)
    {
        try
        {
            var installations = await cache.GetOrCreateAsync(CacheKey, async _ =>
                await source.DownloadAsync(await energies.GetAllAsync(cancellationToken), cancellationToken));
            return Ok(installations);
        }
        catch (HttpRequestException)
        {
            return Problem(statusCode: StatusCodes.Status503ServiceUnavailable,
                title: "Le registre des installations de l'OFEN est momentanément indisponible.");
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return Problem(statusCode: StatusCodes.Status503ServiceUnavailable,
                title: "Le registre des installations de l'OFEN ne répond pas.");
        }
        catch (InvalidDataException)
        {
            return Problem(statusCode: StatusCodes.Status502BadGateway,
                title: "Le registre des installations de l'OFEN a renvoyé un fichier illisible.");
        }
    }
}
