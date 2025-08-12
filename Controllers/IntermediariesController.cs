using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TransferHubAPI.Data;
using TransferHubAPI.Models;

namespace TransferHubAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IntermediariesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public IntermediariesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Intermediaries
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Intermediary>>> GetIntermediaries()
        {
            return await _context.Intermediaries.ToListAsync();
        }

        // GET: api/Intermediaries/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Intermediary>> GetIntermediary(int id)
        {
            var intermediary = await _context.Intermediaries.FindAsync(id);

            if (intermediary == null)
            {
                return NotFound();
            }

            return intermediary;
        }

        // GET: api/Intermediaries/type/{type}
        [HttpGet("type/{type}")]
        public async Task<ActionResult<IEnumerable<Intermediary>>> GetIntermediariesByType(string type)
        {
            return await _context.Intermediaries
                .Where(i => i.Type.ToLower() == type.ToLower())
                .ToListAsync();
        }

        // PUT: api/Intermediaries/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutIntermediary(int id, Intermediary intermediary)
        {
            if (id != intermediary.IntermediaryID)
            {
                return BadRequest();
            }

            _context.Entry(intermediary).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!IntermediaryExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Intermediaries
        [HttpPost]
        public async Task<ActionResult<Intermediary>> PostIntermediary(Intermediary intermediary)
        {
            _context.Intermediaries.Add(intermediary);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetIntermediary", new { id = intermediary.IntermediaryID }, intermediary);
        }

        // DELETE: api/Intermediaries/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteIntermediary(int id)
        {
            var intermediary = await _context.Intermediaries.FindAsync(id);
            if (intermediary == null)
            {
                return NotFound();
            }

            _context.Intermediaries.Remove(intermediary);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool IntermediaryExists(int id)
        {
            return _context.Intermediaries.Any(e => e.IntermediaryID == id);
        }
    }
} 