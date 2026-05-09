using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using H2BIG.Web.Data;
using H2BIG.Web.Models;
using H2BIG.Web.ViewModels;

namespace H2BIG.Web.Controllers
{
    [Authorize(Roles = "rider")]
    public class RiderController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RiderController(ApplicationDbContext context)
        {
            _context = context;
        }

        private int GetCurrentUserId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        // GET: /Rider/Dashboard — View assigned deliveries
        public async Task<IActionResult> Dashboard()
        {
            int riderId = GetCurrentUserId();

            var assignedDeliveries = await _context.Transactions
                .Where(t => t.RiderId == riderId && t.Status != "completed" && t.Status != "cancelled")
                .Include(t => t.Customer)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            return View(assignedDeliveries);
        }

        // POST: /Rider/Checkout/5 — Rider departs for delivery
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(int id)
        {
            int riderId = GetCurrentUserId();
            var transaction = await _context.Transactions
                .FirstOrDefaultAsync(t => t.Id == id && t.RiderId == riderId);

            if (transaction == null) return NotFound();

            transaction.Status = "out_for_delivery";
            _context.Update(transaction);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Departure confirmed. Safe travels!";
            return RedirectToAction(nameof(Dashboard));
        }

        // GET: /Rider/Remittance/5 — Form to record delivery results
        public async Task<IActionResult> Remittance(int id)
        {
            int riderId = GetCurrentUserId();
            var transaction = await _context.Transactions
                .Include(t => t.Customer)
                .FirstOrDefaultAsync(t => t.Id == id && t.RiderId == riderId);

            if (transaction == null) return NotFound();

            var model = new RemittanceViewModel
            {
                TransactionId = transaction.Id
            };

            ViewData["Transaction"] = transaction;
            return View(model);
        }

        // POST: /Rider/Remittance — Submit delivery results
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remittance(RemittanceViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var tx = await _context.Transactions
                    .Include(t => t.Customer)
                    .FirstOrDefaultAsync(t => t.Id == model.TransactionId);
                ViewData["Transaction"] = tx;
                return View(model);
            }

            int riderId = GetCurrentUserId();
            var transaction = await _context.Transactions
                .FirstOrDefaultAsync(t => t.Id == model.TransactionId && t.RiderId == riderId);

            if (transaction == null) return NotFound();

            using var dbTransaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Record bottle ledger
                var ledgerEntry = new BottleLedger
                {
                    CustomerId = transaction.CustomerId,
                    TransactionId = transaction.Id,
                    BottlesOut = model.BottlesDelivered,
                    BottlesIn = model.EmptiesCollected,
                    RecordedAt = DateTime.Now
                };
                _context.BottleLedger.Add(ledgerEntry);

                // Update customer bottle debt
                var customer = await _context.Customers.FindAsync(transaction.CustomerId);
                if (customer != null)
                {
                    customer.BottleDebt += (model.BottlesDelivered - model.EmptiesCollected);
                    _context.Customers.Update(customer);
                }

                // Set status to "rider_pending" — awaits staff verification
                transaction.Status = "rider_pending";
                transaction.TotalAmount = model.CashCollected;
                _context.Transactions.Update(transaction);

                await _context.SaveChangesAsync();
                await dbTransaction.CommitAsync();

                TempData["Success"] = "Remittance submitted. Awaiting staff verification.";
                return RedirectToAction(nameof(Dashboard));
            }
            catch (Exception)
            {
                await dbTransaction.RollbackAsync();
                TempData["Error"] = "An error occurred while submitting remittance.";
                return RedirectToAction(nameof(Remittance), new { id = model.TransactionId });
            }
        }

        // GET: /Rider/History — View completed deliveries
        public async Task<IActionResult> History()
        {
            int riderId = GetCurrentUserId();

            var completed = await _context.Transactions
                .Where(t => t.RiderId == riderId && t.Status == "completed")
                .Include(t => t.Customer)
                .OrderByDescending(t => t.CreatedAt)
                .Take(50)
                .ToListAsync();

            return View(completed);
        }
    }
}
