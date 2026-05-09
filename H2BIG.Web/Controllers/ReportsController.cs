using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using H2BIG.Web.Data;
using H2BIG.Web.ViewModels;

namespace H2BIG.Web.Controllers
{
    [Authorize(Roles = "admin")]
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Reports — Admin Dashboard with KPIs
        public async Task<IActionResult> Index()
        {
            var today = DateTime.Today;
            var monthStart = new DateTime(today.Year, today.Month, 1);

            var dashboard = new DashboardViewModel
            {
                TotalCustomers = await _context.Customers.CountAsync(),
                TotalProducts = await _context.Products.CountAsync(p => p.IsActive),

                TotalTransactionsToday = await _context.Transactions
                    .CountAsync(t => t.CreatedAt.Date == today),

                PendingDeliveries = await _context.Transactions
                    .CountAsync(t => t.Status == "pending" || t.Status == "out_for_delivery"),

                TotalSalesToday = await _context.Transactions
                    .Where(t => t.Status == "completed" && t.CreatedAt.Date == today)
                    .SumAsync(t => t.TotalAmount),

                TotalSalesThisMonth = await _context.Transactions
                    .Where(t => t.Status == "completed" && t.CreatedAt >= monthStart)
                    .SumAsync(t => t.TotalAmount),

                TotalBottlesOut = await _context.BottleLedger.SumAsync(bl => bl.BottlesOut),
                TotalBottlesIn = await _context.BottleLedger.SumAsync(bl => bl.BottlesIn),
                NetBottleDebt = await _context.Customers.SumAsync(c => c.BottleDebt),

                RecentTransactions = await _context.Transactions
                    .Include(t => t.Customer)
                    .OrderByDescending(t => t.CreatedAt)
                    .Take(10)
                    .Select(t => new RecentTransactionItem
                    {
                        Id = t.Id,
                        CustomerName = t.Customer != null ? t.Customer.FullName : "N/A",
                        Amount = t.TotalAmount,
                        Status = t.Status,
                        Type = t.Type,
                        CreatedAt = t.CreatedAt
                    })
                    .ToListAsync()
            };

            return View(dashboard);
        }

        // GET: /Reports/Sales — Detailed sales report
        public async Task<IActionResult> Sales(DateTime? from, DateTime? to)
        {
            var fromDate = from ?? DateTime.Today.AddDays(-30);
            var toDate = to ?? DateTime.Today;

            ViewData["FromDate"] = fromDate.ToString("yyyy-MM-dd");
            ViewData["ToDate"] = toDate.ToString("yyyy-MM-dd");

            var transactions = await _context.Transactions
                .Where(t => t.Status == "completed"
                    && t.CreatedAt.Date >= fromDate.Date
                    && t.CreatedAt.Date <= toDate.Date)
                .Include(t => t.Customer)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            ViewData["TotalSales"] = transactions.Sum(t => t.TotalAmount);
            ViewData["TransactionCount"] = transactions.Count;

            return View(transactions);
        }

        // GET: /Reports/DebtAlerts — Customers with high bottle debt
        public async Task<IActionResult> DebtAlerts()
        {
            var customers = await _context.Customers
                .Where(c => c.BottleDebt > 0)
                .OrderByDescending(c => c.BottleDebt)
                .ToListAsync();

            return View(customers);
        }

        // GET: /Reports/Verification — Staff verifies rider remittances
        [Authorize(Roles = "admin,staff")]
        public async Task<IActionResult> Verification()
        {
            var pendingRemittances = await _context.Transactions
                .Where(t => t.Status == "rider_pending")
                .Include(t => t.Customer)
                .Include(t => t.Rider)
                .Include(t => t.BottleLedgerEntries)
                .OrderBy(t => t.CreatedAt)
                .ToListAsync();

            return View(pendingRemittances);
        }

        // POST: /Reports/VerifyRemittance/5 — Staff approves a rider's remittance
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "admin,staff")]
        public async Task<IActionResult> VerifyRemittance(int id)
        {
            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction == null) return NotFound();

            transaction.Status = "completed";
            _context.Update(transaction);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Transaction #{id} verified and completed.";
            return RedirectToAction(nameof(Verification));
        }
    }
}
