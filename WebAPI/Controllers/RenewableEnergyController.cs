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
        public ActionResult<IEnumerable<EnergyType>> GetAll() => Ok(store.GetAll());

        // GET: api/renewableenergy/{id}
        [HttpGet("{id}")]
        public ActionResult<EnergyType> GetById(string id)
        {
            var energy = store.Find(id);

            return energy is null ? NotFound() : Ok(energy);
        }
    }
}
