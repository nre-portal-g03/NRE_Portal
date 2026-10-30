using Microsoft.AspNetCore.Mvc;
using WebAPI.Data;
using WebAPI.Models;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RenewableEnergyController(EnergyStore store) : ControllerBase
    {
        // GET: api/renewableenergy
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EnergyType>>> GetAll(CancellationToken cancellationToken) =>
            Ok(await store.GetAllAsync(cancellationToken));

        // GET: api/renewableenergy/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<EnergyType>> GetById(string id, CancellationToken cancellationToken)
        {
            var energy = await store.FindAsync(id, cancellationToken);

            return energy is null ? NotFound() : Ok(energy);
        }
    }
}
