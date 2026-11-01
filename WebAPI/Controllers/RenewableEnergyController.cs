using Microsoft.AspNetCore.Mvc;
using WebAPI.Data;
using WebAPI.Models;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    /// <summary>Expose les types d’énergies renouvelables.</summary>
    public class RenewableEnergyController(EnergyStore store) : ControllerBase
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
    }
}
