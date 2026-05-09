using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using H2BIG.Web.Data;
using H2BIG.Web.ViewModels;

namespace H2BIG.Web.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var role = User.FindFirstValue(ClaimTypes.Role);

            // Redirect riders to their own dashboard
            if (role == "rider")
                return RedirectToAction("Dashboard", "Rider");

            // Build staff/admin dashboard
            var today = DateTime.Today;

            var dashboard = new DashboardViewModel
            {
                TotalCustomers = await _context.Customers.CountAsync(),
                TotalProducts = await _context.Products.CountAsync(p => p.IsActive),

                TotalTransactionsToday = await _context.Transactions
                    .CountAsync(t => t.CreatedAt.Date == today),

                PendingDeliveries = await _context.Transactions
                    .CountAsync(t => t.Status == "pending" || t.Status == "out_for_delivery" || t.Status == "rider_pending"),

                TotalSalesToday = await _context.Transactions
                    .Where(t => t.Status == "completed" && t.CreatedAt.Date == today)
                    .SumAsync(t => t.TotalAmount),

                RecentTransactions = await _context.Transactions
                    .Include(t => t.Customer)
                    .OrderByDescending(t => t.CreatedAt)
                    .Take(5)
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

        public IActionResult Privacy()
        {
            return View();
        }
    }
}
