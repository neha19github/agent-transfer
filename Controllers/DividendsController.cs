using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TransferHubAPI.Data;
using TransferHubAPI.Models;

namespace TransferHubAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DividendsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DividendsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Dividends
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Dividend>>> GetDividends()
        {
            return await _context.Dividends
                .Include(d => d.Fund)
                .OrderByDescending(d => d.Date)
                .ToListAsync();
        }

        // GET: api/Dividends/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Dividend>> GetDividend(int id)
        {
            var dividend = await _context.Dividends
                .Include(d => d.Fund)
                .FirstOrDefaultAsync(d => d.DividendID == id);

            if (dividend == null)
            {
                return NotFound();
            }

            return dividend;
        }

        // GET: api/Dividends/fund/5
        [HttpGet("fund/{fundId}")]
        public async Task<ActionResult<IEnumerable<Dividend>>> GetDividendsByFund(int fundId)
        {
            return await _context.Dividends
                .Include(d => d.Fund)
                .Where(d => d.FundID == fundId)
                .OrderByDescending(d => d.Date)
                .ToListAsync();
        }

        // GET: api/Dividends/daterange
        [HttpGet("daterange")]
        public async Task<ActionResult<IEnumerable<Dividend>>> GetDividendsByDateRange(DateTime startDate, DateTime endDate)
        {
            return await _context.Dividends
                .Include(d => d.Fund)
                .Where(d => d.Date >= startDate && d.Date <= endDate)
                .OrderByDescending(d => d.Date)
                .ToListAsync();
        }

        // PUT: api/Dividends/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDividend(int id, Dividend dividend)
        {
            if (id != dividend.DividendID)
            {
                return BadRequest();
            }

            _context.Entry(dividend).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DividendExists(id))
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

        // POST: api/Dividends
        [HttpPost]
        public async Task<ActionResult<Dividend>> PostDividend(Dividend dividend)
        {
            _context.Dividends.Add(dividend);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetDividend", new { id = dividend.DividendID }, dividend);
        }

        // DELETE: api/Dividends/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDividend(int id)
        {
            var dividend = await _context.Dividends.FindAsync(id);
            if (dividend == null)
            {
                return NotFound();
            }

            _context.Dividends.Remove(dividend);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool DividendExists(int id)
        {
            return _context.Dividends.Any(e => e.DividendID == id);
        }
    }
} 