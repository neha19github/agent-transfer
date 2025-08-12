using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TransferHubAPI.Data;
using TransferHubAPI.Models;

namespace TransferHubAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TransactionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Transactions
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Transaction>>> GetTransactions()
        {
            return await _context.Transactions
                .Include(t => t.Account)
                .ThenInclude(a => a.Investor)
                .Include(t => t.Account)
                .ThenInclude(a => a.Fund)
                .OrderByDescending(t => t.Date)
                .ToListAsync();
        }

        // GET: api/Transactions/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Transaction>> GetTransaction(int id)
        {
            var transaction = await _context.Transactions
                .Include(t => t.Account)
                .ThenInclude(a => a.Investor)
                .Include(t => t.Account)
                .ThenInclude(a => a.Fund)
                .FirstOrDefaultAsync(t => t.TransactionID == id);

            if (transaction == null)
            {
                return NotFound();
            }

            return transaction;
        }

        // GET: api/Transactions/account/5
        [HttpGet("account/{accountId}")]
        public async Task<ActionResult<IEnumerable<Transaction>>> GetTransactionsByAccount(int accountId)
        {
            return await _context.Transactions
                .Include(t => t.Account)
                .ThenInclude(a => a.Fund)
                .Where(t => t.AccountID == accountId)
                .OrderByDescending(t => t.Date)
                .ToListAsync();
        }

        // GET: api/Transactions/type/{type}
        [HttpGet("type/{type}")]
        public async Task<ActionResult<IEnumerable<Transaction>>> GetTransactionsByType(string type)
        {
            return await _context.Transactions
                .Include(t => t.Account)
                .ThenInclude(a => a.Investor)
                .Include(t => t.Account)
                .ThenInclude(a => a.Fund)
                .Where(t => t.Type.ToLower() == type.ToLower())
                .OrderByDescending(t => t.Date)
                .ToListAsync();
        }

        // GET: api/Transactions/daterange
        [HttpGet("daterange")]
        public async Task<ActionResult<IEnumerable<Transaction>>> GetTransactionsByDateRange(DateTime startDate, DateTime endDate)
        {
            return await _context.Transactions
                .Include(t => t.Account)
                .ThenInclude(a => a.Investor)
                .Include(t => t.Account)
                .ThenInclude(a => a.Fund)
                .Where(t => t.Date >= startDate && t.Date <= endDate)
                .OrderByDescending(t => t.Date)
                .ToListAsync();
        }

        // PUT: api/Transactions/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTransaction(int id, Transaction transaction)
        {
            if (id != transaction.TransactionID)
            {
                return BadRequest();
            }

            _context.Entry(transaction).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TransactionExists(id))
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

        // POST: api/Transactions
        [HttpPost]
        public async Task<ActionResult<Transaction>> PostTransaction(Transaction transaction)
        {
            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetTransaction", new { id = transaction.TransactionID }, transaction);
        }

        // DELETE: api/Transactions/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTransaction(int id)
        {
            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction == null)
            {
                return NotFound();
            }

            _context.Transactions.Remove(transaction);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TransactionExists(int id)
        {
            return _context.Transactions.Any(e => e.TransactionID == id);
        }
    }
} 