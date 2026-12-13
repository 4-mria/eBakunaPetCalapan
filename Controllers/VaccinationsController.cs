using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using eBakunaPetCalapan.Models;
using eBakunaPetCalapan.Services;
using eBakunaPetCalapan.ViewModels;

namespace eBakunaPetCalapan.Controllers
{
    // Restricted exclusively to CityAdmin and CityVetStaff
    [Authorize(Roles = "CityAdmin,CityVetStaff")]
    public class VaccinationsController : Controller
    {
        private readonly IPetVaccinationService _service;

        public VaccinationsController(IPetVaccinationService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Administer(int petId, int? appointmentId)
        {
            var pet = await _service.GetPetByIdAsync(petId);
            if (pet == null) return NotFound();

            var vaccines = await _service.GetVaccinesForSpeciesAsync(pet.Species);
            ViewBag.VaccineList = new SelectList(vaccines, "Id", "VaccineName");

            var model = new VaccinationFormViewModel
            {
                PetId = pet.Id,
                AppointmentId = appointmentId,
                PetName = pet.PetName,
                Species = pet.Species,
                OwnerName = pet.OwnerName,
                // Automatically pre-fill VaccinatorName with the logged-in CityVetStaff's FullName
                VaccinatorName = User.Identity?.Name ?? string.Empty
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Administer(VaccinationFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var vaccines = await _service.GetVaccinesForSpeciesAsync(model.Species);
                ViewBag.VaccineList = new SelectList(vaccines, "Id", "VaccineName");
                return View(model);
            }

            var record = new VaccinationRecord
            {
                PetId = model.PetId,
                VaccineCatalogId = model.VaccineCatalogId,
                DateAdministered = model.DateAdministered,
                BatchNumber = model.BatchNumber,
                VaccinatorName = model.VaccinatorName
            };

            bool success = await _service.AdministerVaccineAsync(record, model.AppointmentId);
            if (!success)
            {
                ModelState.AddModelError("", "Selected vaccine is out of stock.");
                var vaccines = await _service.GetVaccinesForSpeciesAsync(model.Species);
                ViewBag.VaccineList = new SelectList(vaccines, "Id", "VaccineName");
                return View(model);
            }

            TempData["SuccessMessage"] = "Vaccination recorded and next booster date computed!";
            return RedirectToAction("DigitalCard", "Pets", new { id = model.PetId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "CityAdmin")]
        public async Task<IActionResult> DeleteRecord(int id, int petId)
        {
            await _service.DeleteVaccinationRecordAsync(id);
            TempData["SuccessMessage"] = "Duplicate vaccination record removed and vaccine stock restored.";
            return RedirectToAction("DigitalCard", "Pets", new { id = petId });
        }
    }
}