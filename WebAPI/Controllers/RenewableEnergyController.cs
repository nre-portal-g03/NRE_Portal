using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RenewableEnergyController : ControllerBase
    {
    }
}

        // GET: api/renewableenergy/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<EnergyType>> GetById(string id)
        {
            var energy = await _context.Energies.FindAsync(id);
            if (energy == null)
            {
                return NotFound();
            }
            return Ok(energy);
        }
    }
}