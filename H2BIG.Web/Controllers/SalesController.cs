using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using H2BIG.Web.Data;
using H2BIG.Web.Models;
using H2BIG.Web.ViewModels;

namespace H2BIG.Web.Controllers
{
    [Authorize(Roles = "admin,staff")]
    public class SalesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SalesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Sales
        public async Task<IActionResult> Index()
        {
            var transactions = await _context.Transactions
                .Include(t => t.Customer)
                .Include(t => t.Rider)
                .OrderByDescending(t => t.CreatedAt)
                .Take(50)
                .ToListAsync();

            return View(transactions);
        }

        // GET: /Sales/Create
        public async Task<IActionResult> Create()
        {
            await PopulateDropdowns();
            return View(new SaleViewModel());
        }

        // POST: /Sales/Create — Process a walk-in sale
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SaleViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdowns();
                return View(model);
            }

            // Get the product and validate stock
            var product = await _context.Products.FindAsync(model.ProductId);
            if (product == null || !product.IsActive)
            {
                ModelState.AddModelError("ProductId", "Product not found or inactive.");
                await PopulateDropdowns();
                return View(model);
            }

            if (product.StockQty < model.Quantity)
            {
                ModelState.AddModelError("Quantity", $"Insufficient stock. Available: {product.StockQty}");
                await PopulateDropdowns();
                return View(model);
            }

            // Calculate total
            decimal totalAmount = product.Price * model.Quantity;

            // Use a database transaction to ensure atomicity
            using var dbTransaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // 1. Create the transaction record
                var transaction = new Transaction
                {
                    CustomerId = model.CustomerId,
                    TotalAmount = totalAmount,
                    Status = "completed",
                    Type = model.Type,
                    CreatedAt = DateTime.Now
                };
                _context.Transactions.Add(transaction);
                await _context.SaveChangesAsync();

                // 2. Update product stock
                product.StockQty -= model.Quantity;
                _context.Products.Update(product);

                // 3. Record bottle ledger entry
                if (model.BottlesOut > 0 || model.BottlesIn > 0)
                {
                    var ledgerEntry = new BottleLedger
                    {
                        CustomerId = model.CustomerId,
                        TransactionId = transaction.Id,
                        BottlesOut = model.BottlesOut,
                        BottlesIn = model.BottlesIn,
                        RecordedAt = DateTime.Now
                    };
                    _context.BottleLedger.Add(ledgerEntry);

                    // 4. Update customer bottle debt
                    var customer = await _context.Customers.FindAsync(model.CustomerId);
                    if (customer != null)
                    {
                        customer.BottleDebt += (model.BottlesOut - model.BottlesIn);
                        _context.Customers.Update(customer);
                    }
                }

                await _context.SaveChangesAsync();
                await dbTransaction.CommitAsync();

                TempData["Success"] = $"Sale completed! Total: ₱{totalAmount:N2}";
                return RedirectToAction("Receipt", new { id = transaction.Id });
            }
            catch (Exception)
            {
                await dbTransaction.RollbackAsync();
                TempData["Error"] = "An error occurred while processing the sale.";
                await PopulateDropdowns();
                return View(model);
            }
        }

        // GET: /Sales/Receipt/5
        public async Task<IActionResult> Receipt(int id)
        {
            var transaction = await _context.Transactions
                .Include(t => t.Customer)
                .Include(t => t.BottleLedgerEntries)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (transaction == null) return NotFound();

            return View(transaction);
        }

        // POST: /Sales/AssignRider — Delegate a delivery to a rider
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignRider(int transactionId, int riderId)
        {
            var transaction = await _context.Transactions.FindAsync(transactionId);
            if (transaction == null) return NotFound();

            var rider = await _context.Users.FindAsync(riderId);
            if (rider == null || rider.Role != "rider")
            {
                TempData["Error"] = "Invalid rider selected.";
                return RedirectToAction(nameof(Index));
            }

            transaction.RiderId = riderId;
            transaction.Type = "delivery";
            transaction.Status = "pending";
            _context.Update(transaction);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Delivery assigned to {rider.Username}.";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropdowns()
        {
            ViewBag.Customers = new SelectList(
                await _context.Customers.OrderBy(c => c.FullName).ToListAsync(),
                "Id", "FullName");

            ViewBag.Products = new SelectList(
                await _context.Products.Where(p => p.IsActive).OrderBy(p => p.Name).ToListAsync(),
                "Id", "Name");

            ViewBag.Riders = new SelectList(
                await _context.Users.Where(u => u.Role == "rider" && u.IsActive).ToListAsync(),
                "Id", "Username");
        }
    }
}
