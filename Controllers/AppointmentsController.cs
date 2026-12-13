using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using eBakunaPetCalapan.Models;
using eBakunaPetCalapan.Services;
using eBakunaPetCalapan.ViewModels;

namespace eBakunaPetCalapan.Controllers
{
    [Authorize(Roles = "CityAdmin,CityVetStaff,CalapanPetOwner")]
    public class AppointmentsController : Controller
    {
        private readonly IPetVaccinationService _service;

        public AppointmentsController(IPetVaccinationService service)
        {
            _service = service;
        }

        // READ: Lists all appointments for CityAdmin/CityVetStaff, or personal appointments for CalapanPetOwner
        public async Task<IActionResult> Index()
        {
            var appointments = await _service.GetAppointmentsAsync();

            if (User.IsInRole("CalapanPetOwner"))
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (int.TryParse(userIdClaim, out int ownerId))
                {
                    appointments = appointments.Where(a => a.Pet?.OwnerId == ownerId).ToList();
                }
            }

            return View(appointments);
        }

        // CREATE: Display booking form
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var pets = await GetAvailablePetsForCurrentUserAsync();
            ViewBag.PetList = new SelectList(pets, "Id", "PetName");
            return View(new AppointmentFormViewModel());
        }

        // CREATE: Save queue slot booking
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AppointmentFormViewModel model)
        {
            int bookedCount = await _service.GetAppointmentCountByDateAsync(model.AppointmentDate);
            if (bookedCount >= 50)
            {
                ModelState.AddModelError("", "Daily queue capacity (50 slots) is already full for this date.");
            }

            if (!ModelState.IsValid)
            {
                var pets = await GetAvailablePetsForCurrentUserAsync();
                ViewBag.PetList = new SelectList(pets, "Id", "PetName");
                return View(model);
            }

            var appointment = new Appointment
            {
                PetId = model.PetId,
                AppointmentDate = model.AppointmentDate,
                TimeSlot = model.TimeSlot
            };

            await _service.CreateAppointmentAsync(appointment);
            TempData["SuccessMessage"] = "Appointment slot booked successfully.";
            return RedirectToAction(nameof(Index));
        }

        private async Task<List<Pet>> GetAvailablePetsForCurrentUserAsync()
        {
            var pets = await _service.GetPetsAsync(string.Empty, 1, 100);
            if (User.IsInRole("CalapanPetOwner"))
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (int.TryParse(userIdClaim, out int ownerId))
                {
                    pets = pets.Where(p => p.OwnerId == ownerId).ToList();
                }
            }
            return pets;
        }
    }
}