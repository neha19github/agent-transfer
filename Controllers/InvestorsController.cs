using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TransferHubAPI.Data;
using TransferHubAPI.Models;

namespace TransferHubAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvestorsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public InvestorsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Investors
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Investor>>> GetInvestors()
        {
            return await _context.Investors.Include(i => i.Accounts).ToListAsync();
        }

        // GET: api/Investors/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Investor>> GetInvestor(int id)
        {
            var investor = await _context.Investors
                .Include(i => i.Accounts)
                .ThenInclude(a => a.Fund)
                .FirstOrDefaultAsync(i => i.InvestorID == id);

            if (investor == null)
            {
                return NotFound();
            }

            return investor;
        }

        // PUT: api/Investors/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutInvestor(int id, Investor investor)
        {
            if (id != investor.InvestorID)
            {
                return BadRequest();
            }

            _context.Entry(investor).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!InvestorExists(id))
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

        // POST: api/Investors
        [HttpPost]
        public async Task<ActionResult<Investor>> PostInvestor(Investor investor)
        {
            _context.Investors.Add(investor);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetInvestor", new { id = investor.InvestorID }, investor);
        }

        // DELETE: api/Investors/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInvestor(int id)
        {
            var investor = await _context.Investors.FindAsync(id);
            if (investor == null)
            {
                return NotFound();
            }

            _context.Investors.Remove(investor);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool InvestorExists(int id)
        {
            return _context.Investors.Any(e => e.InvestorID == id);
        }
    }
} 