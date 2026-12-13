using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using eBakunaPetCalapan.Models;
using eBakunaPetCalapan.Services;
using eBakunaPetCalapan.ViewModels;

namespace eBakunaPetCalapan.Controllers
{
    [Authorize(Roles = "CityAdmin,CityVetStaff,CalapanPetOwner")]
    public class PetsController : Controller
    {
        private readonly IPetVaccinationService _service;

        public PetsController(IPetVaccinationService service)
        {
            _service = service;
        }

        // READ: Display pet records & role-specific dashboard stats
        public async Task<IActionResult> Index(string searchTerm, int page = 1)
        {
            const int pageSize = 10;
            if (page < 1) page = 1;

            var pets = await _service.GetPetsAsync(searchTerm ?? string.Empty, page, pageSize);
            int myUpcomingAppointments = 0;
            int myCompletedVaccinations = 0;

            if (User.IsInRole("CalapanPetOwner"))
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (int.TryParse(userIdClaim, out int ownerId))
                {
                    pets = pets.Where(p => p.OwnerId == ownerId).ToList();

                    var allAppointments = await _service.GetAppointmentsAsync();
                    myUpcomingAppointments = allAppointments
                        .Count(a => a.Pet?.OwnerId == ownerId && a.Status == "Pending");

                    foreach (var p in pets)
                    {
                        var petWithRecords = await _service.GetPetWithRecordsAsync(p.Id);
                        if (petWithRecords != null)
                        {
                            myCompletedVaccinations += petWithRecords.VaccinationRecords.Count;
                        }
                    }
                }
            }

            var totalPets = User.IsInRole("CalapanPetOwner")
                ? pets.Count
                : await _service.GetTotalPetsAsync(searchTerm ?? string.Empty);

            var viewModel = new PetListViewModel
            {
                Pets = pets,
                Vaccines = await _service.GetAllVaccinesAsync(),
                SearchTerm = searchTerm ?? string.Empty,
                CurrentPage = page,
                PageSize = pageSize,
                TotalPets = totalPets,
                TotalPages = (int)Math.Ceiling(totalPets / (double)pageSize),
                TodayQueueCount = await _service.GetAppointmentCountByDateAsync(DateTime.Today),
                TotalVaccinationsCount = await _service.GetTotalVaccinationsCountAsync(),
                MyUpcomingAppointmentsCount = myUpcomingAppointments,
                MyCompletedVaccinationsCount = myCompletedVaccinations
            };

            return View(viewModel);
        }

        // CREATE: Display form
        [HttpGet]
        public IActionResult Create()
        {
            var model = new PetFormViewModel();

            if (User.IsInRole("CalapanPetOwner"))
            {
                model.OwnerName = User.Identity?.Name ?? string.Empty;
            }

            return View(model);
        }

        // CREATE: Save pet
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PetFormViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            if (await _service.PetCodeExistsAsync(model.PetCode))
            {
                ModelState.AddModelError("PetCode", "Pet registry code already exists.");
                return View(model);
            }

            var pet = new Pet
            {
                PetCode = model.PetCode,
                PetName = model.PetName,
                Species = model.Species,
                Breed = model.Breed,
                OwnerName = model.OwnerName,
                Barangay = model.Barangay,
                Address = model.Address
            };

            if (User.IsInRole("CalapanPetOwner"))
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (int.TryParse(userIdClaim, out int parsedOwnerId))
                {
                    pet.OwnerId = parsedOwnerId;
                }
            }

            await _service.CreatePetAsync(pet);
            TempData["SuccessMessage"] = "Pet successfully registered in e-BakunaPet Calapan.";
            return RedirectToAction(nameof(Index));
        }

        // UPDATE: Display form
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var pet = await _service.GetPetByIdAsync(id);
            if (pet == null) return NotFound();

            if (User.IsInRole("CalapanPetOwner") && !IsOwnedByCurrentUser(pet))
            {
                return Forbid();
            }

            var model = new PetFormViewModel
            {
                Id = pet.Id,
                PetCode = pet.PetCode,
                PetName = pet.PetName,
                Species = pet.Species,
                Breed = pet.Breed,
                OwnerName = pet.OwnerName,
                Barangay = pet.Barangay,
                Address = pet.Address
            };
            return View(model);
        }

        // UPDATE: Save changes
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PetFormViewModel model)
        {
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            var pet = await _service.GetPetByIdAsync(id);
            if (pet == null) return NotFound();

            if (User.IsInRole("CalapanPetOwner") && !IsOwnedByCurrentUser(pet))
            {
                return Forbid();
            }

            if (await _service.PetCodeExistsAsync(model.PetCode, id))
            {
                ModelState.AddModelError("PetCode", "Pet registry code already exists.");
                return View(model);
            }

            pet.PetCode = model.PetCode;
            pet.PetName = model.PetName;
            pet.Species = model.Species;
            pet.Breed = model.Breed;
            pet.OwnerName = model.OwnerName;
            pet.Barangay = model.Barangay;
            pet.Address = model.Address;

            await _service.UpdatePetAsync(pet);
            TempData["SuccessMessage"] = "Pet record successfully updated.";
            return RedirectToAction(nameof(Index));
        }

        // DELETE: Restricted strictly to CityAdmin
        [HttpGet]
        [Authorize(Roles = "CityAdmin")]
        public async Task<IActionResult> Delete(int id)
        {
            var pet = await _service.GetPetByIdAsync(id);
            if (pet == null) return NotFound();
            return View(pet);
        }

        // DELETE: Confirm deletion
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "CityAdmin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _service.DeletePetAsync(id);
            TempData["SuccessMessage"] = "Pet record successfully deleted.";
            return RedirectToAction(nameof(Index));
        }

        // DIGITAL VACCINATION CARD GENERATOR
        [HttpGet]
        public async Task<IActionResult> DigitalCard(int id)
        {
            var pet = await _service.GetPetWithRecordsAsync(id);
            if (pet == null) return NotFound();

            if (User.IsInRole("CalapanPetOwner") && !IsOwnedByCurrentUser(pet))
            {
                return Forbid();
            }

            return View(pet);
        }

        private bool IsOwnedByCurrentUser(Pet pet)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out int ownerId) && pet.OwnerId == ownerId;
        }
    }
}