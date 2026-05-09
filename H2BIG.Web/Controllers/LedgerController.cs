using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using H2BIG.Web.Data;

namespace H2BIG.Web.Controllers
{
    [Authorize(Roles = "admin,staff")]
    public class LedgerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LedgerController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Ledger — View all customers with their bottle debt
        public async Task<IActionResult> Index(string? search)
        {
            var query = _context.Customers.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c => c.FullName.Contains(search));
            }

            ViewData["CurrentSearch"] = search;
            var customers = await query
                .Where(c => c.BottleDebt != 0)
                .OrderByDescending(c => c.BottleDebt)
                .ToListAsync();

            return View(customers);
        }

        // GET: /Ledger/History/5 — View bottle movement history for a customer
        public async Task<IActionResult> History(int? id)
        {
            if (id == null) return NotFound();

            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return NotFound();

            var ledgerEntries = await _context.BottleLedger
                .Where(bl => bl.CustomerId == id)
                .Include(bl => bl.Transaction)
                .OrderByDescending(bl => bl.RecordedAt)
                .ToListAsync();

            ViewData["Customer"] = customer;
            return View(ledgerEntries);
        }
    }
}
