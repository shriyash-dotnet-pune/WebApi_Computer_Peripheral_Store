using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApi_Computer_Peripheral_Store.Data;
using WebApi_Computer_Peripheral_Store.Models;

namespace WebApi_Computer_Peripheral_Store.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PeripheralsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public PeripheralsController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: api/peripherals
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Peripheral>>> GetAll()
        {
            var list = await _db.Peripherals.AsNoTracking().ToListAsync();
            return Ok(list);
        }

        // GET: api/peripherals/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Peripheral>> GetById(int id)
        {
            var p = await _db.Peripherals.FindAsync(id);
            if (p == null) return NotFound();
            return Ok(p);
        }

        // POST: api/peripherals
        [HttpPost]
        public async Task<ActionResult<Peripheral>> Create(Peripheral peripheral)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            peripheral.AddedDate = DateTime.UtcNow;
            _db.Peripherals.Add(peripheral);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = peripheral.Id }, peripheral);
        }

        // PUT: api/peripherals/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, Peripheral peripheral)
        {
            if (id != peripheral.Id) return BadRequest("Id mismatch");
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var exists = await _db.Peripherals.AnyAsync(x => x.Id == id);
            if (!exists) return NotFound();

            _db.Entry(peripheral).State = EntityState.Modified;
            await _db.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/peripherals/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var p = await _db.Peripherals.FindAsync(id);
            if (p == null) return NotFound();

            _db.Peripherals.Remove(p);
            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}
