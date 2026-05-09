using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using H2BIG.Web.Data;
using H2BIG.Web.Models;

namespace H2BIG.Web.Controllers
{
    [Authorize(Roles = "admin")]
    public class UsersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Users
        public async Task<IActionResult> Index(string? search)
        {
            var query = _context.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(u => u.Username.Contains(search) || u.Role.Contains(search));
            }

            ViewData["CurrentSearch"] = search;
            var users = await query.OrderBy(u => u.Username).ToListAsync();
            return View(users);
        }

        // GET: /Users/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Users/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string username, string password, string role)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("", "Username and password are required.");
                return View();
            }

            // Check for duplicate username
            bool exists = await _context.Users.AnyAsync(u => u.Username == username);
            if (exists)
            {
                ModelState.AddModelError("", "Username already exists.");
                return View();
            }

            // Validate role
            var validRoles = new[] { "admin", "staff", "rider" };
            if (!validRoles.Contains(role))
            {
                ModelState.AddModelError("", "Invalid role selected.");
                return View();
            }

            var user = new User
            {
                Username = username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                Role = role,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"User '{username}' created successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Users/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            return View(user);
        }

        // POST: /Users/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, string role, bool isActive)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            var validRoles = new[] { "admin", "staff", "rider" };
            if (!validRoles.Contains(role))
            {
                ModelState.AddModelError("", "Invalid role selected.");
                return View(user);
            }

            user.Role = role;
            user.IsActive = isActive;
            _context.Update(user);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"User '{user.Username}' updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Users/ResetPassword/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(int id, string newPassword)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6)
            {
                TempData["Error"] = "Password must be at least 6 characters.";
                return RedirectToAction(nameof(Edit), new { id });
            }

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            _context.Update(user);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Password for '{user.Username}' has been reset.";
            return RedirectToAction(nameof(Index));
        }
    }
}
