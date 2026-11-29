using Microsoft.AspNetCore.Mvc;
using WebAPI.Data;
using WebAPI.Models;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/installations")]
/// <summary>Expose les installations privées du portail.</summary>
public sealed class InstallationsController(
    InstallationStore store, SwissAddressGeocoder geocoder, EnergyStore energies) : ControllerBase
{
    [HttpGet]
    /// <summary>Retourne toutes les installations enregistrées.</summary>
    /// <param name="cancellationToken">Jeton d’annulation de la requête HTTP.</param>
    /// <returns>La liste des installations.</returns>
    public async Task<ActionResult<IReadOnlyList<Installation>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await store.GetAllAsync(cancellationToken));

    [HttpPost]
    /// <summary>Valide et enregistre une nouvelle installation.</summary>
    /// <param name="input">Les données saisies par l’utilisateur.</param>
    /// <param name="cancellationToken">Jeton d’annulation de la requête HTTP.</param>
    /// <returns>L’installation créée ou le détail de l’erreur.</returns>
    public async Task<ActionResult<Installation>> Create(
        InstallationInput input, CancellationToken cancellationToken)
    {
        var energy = await energies.FindAsync(input.EnergyTypeId, cancellationToken);
        if (energy is null)
        {
            ModelState.AddModelError(nameof(input.EnergyTypeId), "Choisissez une énergie existante.");
            return ValidationProblem(ModelState);
        }

        (double Latitude, double Longitude)? location;
        try
        {
            location = await geocoder.FindAsync(input.Street, input.HouseNumber,
                input.PostalCode, input.Locality, cancellationToken);
        }
        catch (HttpRequestException)
        {
            return Problem(statusCode: StatusCodes.Status503ServiceUnavailable,
                title: "Le service de localisation est momentanément indisponible.");
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return Problem(statusCode: StatusCodes.Status503ServiceUnavailable,
                title: "Le service de localisation ne répond pas.");
        }

        if (location is null)
        {
            ModelState.AddModelError(nameof(input.Street),
                "Adresse introuvable. Vérifiez la rue, le numéro, le NPA et la localité.");
            return ValidationProblem(ModelState);
        }

        var installation = new Installation
        {
            Street = input.Street.Trim(),
            HouseNumber = input.HouseNumber.Trim(),
            PostalCode = input.PostalCode.Trim(),
            Locality = input.Locality.Trim(),
            EnergyTypeId = energy.Id,
            EnergyType = energy,
            OrientationDegrees = input.OrientationDegrees!.Value,
            SlopeDegrees = input.SlopeDegrees!.Value,
            LengthMeters = input.LengthMeters!.Value,
            WidthMeters = input.WidthMeters!.Value,
            IntegrationType = energy.Id == "pv" ? input.IntegrationType : null,
            PvCellType = energy.Id == "pv" ? input.PvCellType : null,
            Latitude = location.Value.Latitude,
            Longitude = location.Value.Longitude
        };

        await store.AddAsync(installation, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, installation);
    }
}
