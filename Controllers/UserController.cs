using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using eBakunaPetCalapan.Data;
using eBakunaPetCalapan.Models;

namespace eBakunaPetCalapan.Controllers
{
    [Authorize(Roles = "CityAdmin")]
    public class UsersController : Controller
    {
        private readonly AppDbContext _context;
        private readonly PasswordHasher<User> _hasher = new();

        public UsersController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Users or /Users/Index
        public async Task<IActionResult> Index(string searchTerm, string roleFilter)
        {
            var query = _context.Users.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(u =>
                    u.FullName.Contains(searchTerm) ||
                    u.Email.Contains(searchTerm) ||
                    u.Barangay.Contains(searchTerm));
            }

            if (!string.IsNullOrWhiteSpace(roleFilter))
            {
                query = query.Where(u => u.Role == roleFilter);
            }

            ViewBag.SearchTerm = searchTerm;
            ViewBag.RoleFilter = roleFilter;

            var users = await query.OrderByDescending(u => u.CreatedAt).ToListAsync();
            return View(users);
        }

        // GET: /Users/Create
        [HttpGet]
        public IActionResult Create() => View(new User());

        // POST: /Users/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(User model, string plainPassword)
        {
            ModelState.Remove("PasswordHash");

            if (string.IsNullOrWhiteSpace(plainPassword) || plainPassword.Length < 6)
            {
                ModelState.AddModelError("", "Password must be at least 6 characters.");
            }

            if (await _context.Users.AnyAsync(u => u.Email == model.Email))
            {
                ModelState.AddModelError("Email", "This email is already registered.");
            }

            if (!ModelState.IsValid) return View(model);

            model.PasswordHash = _hasher.HashPassword(model, plainPassword);
            model.IsActive = true;
            model.CreatedAt = DateTime.UtcNow;

            _context.Users.Add(model);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"{model.Role} account for {model.FullName} created successfully.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Users/ToggleStatus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            user.IsActive = !user.IsActive;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Account for {user.FullName} is now {(user.IsActive ? "Active" : "Inactive")}.";
            return RedirectToAction(nameof(Index));
        }
    }
}