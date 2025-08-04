using CrazyMusiciansApi.Data;
using CrazyMusiciansApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrazyMusiciansApi.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class MusiciansController : ControllerBase
    {
        private readonly CrazyMusiciansContext _context;
        public MusiciansController(CrazyMusiciansContext context)
        {
            _context = context;

            // Seed example data
            if (!_context.Musicians.Any())
            {
                _context.Musicians.AddRange(
                    new Musician { Name = "Zany Zoe", Instrument = "Accordion", Genre = "Folk", YearsActive = 5 },
                    new Musician { Name = "Mad Max", Instrument = "Theremin", Genre = "Experimental", YearsActive = 2 }
                );
                _context.SaveChanges();
            }
        }

        // GET api/v1/musicians
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Musician>>> GetAll()
        {
            return await _context.Musicians.ToListAsync();
        }

        // GET api/v1/musicians/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Musician>> GetById(int id)
        {
            var musician = await _context.Musicians.FindAsync(id);
            if (musician == null) return NotFound();
            return musician;
        }

        // GET api/v1/musicians/search?name=Zoe
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Musician>>> Search([FromQuery] string name)
        {
            var list = await _context.Musicians
                                     .Where(m => m.Name.Contains(name))
                                     .ToListAsync();
            return list;
        }

        // POST api/v1/musicians
        [HttpPost]
        public async Task<ActionResult<Musician>> Create(Musician musician)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            _context.Musicians.Add(musician);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = musician.Id }, musician);
        }

        // PUT api/v1/musicians/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, Musician musician)
        {
            if (id != musician.Id) return BadRequest("ID mismatch");
            if (!ModelState.IsValid) return BadRequest(ModelState);

            _context.Entry(musician).State = EntityState.Modified;
            try { await _context.SaveChangesAsync(); }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Musicians.Any(e => e.Id == id))
                    return NotFound();
                throw;
            }
            return NoContent();
        }

        // PATCH api/v1/musicians/{id}
        [HttpPatch("{id:int}")]
        public async Task<IActionResult> PartialUpdate(int id, JsonPatchDocument<Musician> patchDoc)
        {
            if (patchDoc == null) return BadRequest();

            var musician = await _context.Musicians.FindAsync(id);
            if (musician == null) return NotFound();

            patchDoc.ApplyTo(musician, ModelState);
            if (!TryValidateModel(musician))
                return ValidationProblem(ModelState);

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE api/v1/musicians/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var musician = await _context.Musicians.FindAsync(id);
            if (musician == null) return NotFound();

            _context.Musicians.Remove(musician);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
