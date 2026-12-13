using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using eBakunaPetCalapan.Data;
using eBakunaPetCalapan.ViewModels;

namespace eBakunaPetCalapan.Controllers
{
    [Authorize(Roles = "CityAdmin")]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Group administered vaccinations by Calapan City Barangay and count the number of vaccinations per barangay
            var barangayStats = await _context.VaccinationRecords
                .Include(r => r.Pet)
                .Where(r => r.Pet != null && !string.IsNullOrEmpty(r.Pet.Barangay))
                .GroupBy(r => r.Pet!.Barangay)
                .Select(g => new
                {
                    Barangay = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count)
                .ToListAsync();

            var allVaccines = await _context.VaccineCatalogs.AsNoTracking().ToListAsync();

            var model = new AdminDashboardViewModel
            {
                TotalPets = await _context.Pets.CountAsync(),
                TotalVaccinations = await _context.VaccinationRecords.CountAsync(),
                TodayQueueCount = await _context.Appointments
                    .CountAsync(a => a.AppointmentDate.Date == DateTime.Today && a.Status != "Cancelled"),
                ActiveUsersCount = await _context.Users.CountAsync(u => u.IsActive),
                BarangayLabels = barangayStats.Select(b => b.Barangay).ToList(),
                BarangayVaccinationCounts = barangayStats.Select(b => b.Count).ToList(),
                LowStockVaccines = allVaccines.Where(v => v.StockQuantity < 50).ToList(),
                AllVaccines = allVaccines,
                Users = await _context.Users.AsNoTracking().OrderByDescending(u => u.CreatedAt).ToListAsync()
            };

            return View(model);
        }
    }
}