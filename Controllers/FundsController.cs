using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TransferHubAPI.Data;
using TransferHubAPI.Models;

namespace TransferHubAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FundsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public FundsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Funds
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Fund>>> GetFunds()
        {
            return await _context.Funds
                .Include(f => f.Accounts)
                .Include(f => f.Dividends)
                .ToListAsync();
        }

        // GET: api/Funds/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Fund>> GetFund(int id)
        {
            var fund = await _context.Funds
                .Include(f => f.Accounts)
                .ThenInclude(a => a.Investor)
                .Include(f => f.Dividends)
                .FirstOrDefaultAsync(f => f.FundID == id);

            if (fund == null)
            {
                return NotFound();
            }

            return fund;
        }

        // PUT: api/Funds/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutFund(int id, Fund fund)
        {
            if (id != fund.FundID)
            {
                return BadRequest();
            }

            _context.Entry(fund).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FundExists(id))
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

        // POST: api/Funds
        [HttpPost]
        public async Task<ActionResult<Fund>> PostFund(Fund fund)
        {
            _context.Funds.Add(fund);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetFund", new { id = fund.FundID }, fund);
        }

        // DELETE: api/Funds/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFund(int id)
        {
            var fund = await _context.Funds.FindAsync(id);
            if (fund == null)
            {
                return NotFound();
            }

            _context.Funds.Remove(fund);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool FundExists(int id)
        {
            return _context.Funds.Any(e => e.FundID == id);
        }
    }
} 