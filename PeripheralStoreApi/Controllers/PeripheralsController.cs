using Microsoft.AspNetCore.Mvc;
using PeripheralStore.Api.Models;
using PeripheralStore.Api.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PeripheralStore.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PeripheralsController : ControllerBase
    {
        private readonly IPeripheralRepository _repo;
        public PeripheralsController(IPeripheralRepository repo)
        {
            _repo = repo;
        }

        // GET api/peripherals
        [HttpGet("GetAllPeripherals")]
        public async Task<ActionResult<IEnumerable<Peripheral>>> GetAll()
        {
            var items = await _repo.GetAllAsync();
            return Ok(items);
        }

        // GET api/peripherals/{id}
        [HttpGet("GetPeripheralsById/{id:int}")]
        public async Task<ActionResult<Peripheral>> Get(int id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        // POST api/peripherals
        [HttpPost("AddPeripherals")]
        public async Task<ActionResult<Peripheral>> Create([FromBody] Peripheral peripheral)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var created = await _repo.AddAsync(peripheral);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        // PUT api/peripherals/{id}
        [HttpPut("Update/{id:int}")]
        public async Task<ActionResult<Peripheral>> Update(int id, [FromBody] Peripheral peripheral)
        {
            if (id != peripheral.Id) return BadRequest("Id mismatch.");
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var exists = await _repo.ExistsAsync(id);
            if (!exists) return NotFound();

            var updated = await _repo.UpdateAsync(peripheral);
            return Ok(updated);
        }

        // DELETE api/peripherals/{id}
        [HttpDelete("Delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repo.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
