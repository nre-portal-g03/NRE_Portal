using Microsoft.AspNetCore.Mvc;
using WebAPI.Data;
using WebAPI.Models;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    /// <summary>Expose les types d’énergies renouvelables.</summary>
    public class RenewableEnergyController(
        EnergyStore store,
        IAnnualEnergySummaryStore summaries,
        SwissgridProductionSource production,
        IEnergyComparisonStore comparisons) : ControllerBase
    {
        // GET: api/renewableenergy
        [HttpGet]
        /// <summary>Retourne tous les types d’énergie disponibles.</summary>
        /// <param name="cancellationToken">Jeton d’annulation de la requête HTTP.</param>
        /// <returns>La liste des types d’énergie.</returns>
        public async Task<ActionResult<IEnumerable<EnergyType>>> GetAll(CancellationToken cancellationToken) =>
            Ok(await store.GetAllAsync(cancellationToken));

        // GET: api/renewableenergy/{id}
        [HttpGet("{id}")]
        /// <summary>Recherche un type d’énergie par identifiant.</summary>
        /// <param name="id">Identifiant du type d’énergie.</param>
        /// <param name="cancellationToken">Jeton d’annulation de la requête HTTP.</param>
        /// <returns>Le type trouvé ou une réponse 404.</returns>
        public async Task<ActionResult<EnergyType>> GetById(string id, CancellationToken cancellationToken)
        {
            var energy = await store.FindAsync(id, cancellationToken);

            return energy is null ? NotFound() : Ok(energy);
        }

        // GET: api/renewableenergy/summary?year=2026
        [HttpGet("summary")]
        /// <summary>Retourne les indicateurs énergétiques sur une année civile.</summary>
        /// <param name="year">Année demandée, ou l’année courante si elle est absente.</param>
        /// <param name="cancellationToken">Jeton d’annulation de la requête HTTP.</param>
        /// <returns>Le résumé annuel de production et de puissance.</returns>
        public async Task<ActionResult<AnnualEnergySummary>> GetSummary(
            [FromQuery] int? year,
            CancellationToken cancellationToken)
        {
            var requestedYear = year ?? DateTime.UtcNow.Year;

            if (requestedYear is < 1 or > 9999)
            {
                return BadRequest("L’année doit être comprise entre 1 et 9999.");
            }

            return Ok(await summaries.GetAsync(requestedYear, cancellationToken));
        }

        // GET: api/renewableenergy/history
        [HttpGet("history")]
        /// <summary>Retourne les dix dernières années de production Swissgrid.</summary>
        /// <param name="cancellationToken">Jeton d’annulation de la requête HTTP.</param>
        /// <returns>Les productions annuelles en kWh et puissances moyennes en kW.</returns>
        public async Task<ActionResult<IReadOnlyList<AnnualEnergySummary>>> GetHistory(
            CancellationToken cancellationToken) =>
            Ok(await production.GetAnnualSummariesAsync(cancellationToken));

        // GET: api/renewableenergy/comparison?year=2025
        /// <summary>Compare la production de chaque type d’énergie entre deux années consécutives.</summary>
        /// <param name="year">Année N, ou la dernière année disponible si elle est absente.</param>
        /// <param name="cancellationToken">Jeton d’annulation de la requête HTTP.</param>
        /// <returns>La production N et N-1 de chaque type d’énergie.</returns>
        [HttpGet("comparison")]
        public async Task<ActionResult<IReadOnlyList<EnergyComparison>>> GetComparison(
            [FromQuery] int? year,
            CancellationToken cancellationToken)
        {
            if (year is < 1 or > 9999)
            {
                return BadRequest("L’année doit être comprise entre 1 et 9999.");
            }

            return Ok(await comparisons.GetAsync(year, cancellationToken));
        }
    }
}
