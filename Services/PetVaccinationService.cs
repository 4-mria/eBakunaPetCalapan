using Microsoft.EntityFrameworkCore;
using eBakunaPetCalapan.Data;
using eBakunaPetCalapan.Models;

namespace eBakunaPetCalapan.Services
{
    public class PetVaccinationService : IPetVaccinationService
    {
        private readonly AppDbContext _context;

        public PetVaccinationService(AppDbContext context)
        {
            _context = context;
        }

        // READ: Search and paginate registered pets
        public async Task<List<Pet>> GetPetsAsync(string searchTerm, int page, int pageSize)
        {
            var query = _context.Pets.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(p =>
                    p.PetCode.Contains(searchTerm) ||
                    p.PetName.Contains(searchTerm) ||
                    p.OwnerName.Contains(searchTerm) ||
                    p.Barangay.Contains(searchTerm));
            }

            return await query
                .OrderByDescending(p => p.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> GetTotalPetsAsync(string searchTerm)
        {
            var query = _context.Pets.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(p =>
                    p.PetCode.Contains(searchTerm) ||
                    p.PetName.Contains(searchTerm) ||
                    p.OwnerName.Contains(searchTerm) ||
                    p.Barangay.Contains(searchTerm));
            }

            return await query.CountAsync();
        }

        public async Task<Pet?> GetPetByIdAsync(int id)
        {
            return await _context.Pets.FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Pet?> GetPetWithRecordsAsync(int id)
        {
            return await _context.Pets
                .Include(p => p.VaccinationRecords)
                .ThenInclude(r => r.VaccineCatalog)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<bool> PetCodeExistsAsync(string petCode, int? excludeId = null)
        {
            return await _context.Pets.AnyAsync(p =>
                p.PetCode == petCode && (!excludeId.HasValue || p.Id != excludeId.Value));
        }

        public async Task CreatePetAsync(Pet pet)
        {
            pet.CreatedAt = DateTime.UtcNow;
            _context.Pets.Add(pet);
            await _context.SaveChangesAsync();
        }

        public async Task UpdatePetAsync(Pet pet)
        {
            pet.UpdatedAt = DateTime.UtcNow;
            _context.Pets.Update(pet);
            await _context.SaveChangesAsync();
        }

        public async Task DeletePetAsync(int id)
        {
            var pet = await _context.Pets.FindAsync(id);
            if (pet != null)
            {
                _context.Pets.Remove(pet);
                await _context.SaveChangesAsync();
            }
        }

        // APPOINTMENTS
        public async Task<List<Appointment>> GetAppointmentsAsync()
        {
            return await _context.Appointments
                .Include(a => a.Pet)
                .OrderBy(a => a.AppointmentDate)
                .ToListAsync();
        }

        public async Task<int> GetAppointmentCountByDateAsync(DateTime date)
        {
            return await _context.Appointments
                .CountAsync(a => a.AppointmentDate.Date == date.Date && a.Status != "Cancelled");
        }

        public async Task CreateAppointmentAsync(Appointment appointment)
        {
            appointment.CreatedAt = DateTime.UtcNow;
            appointment.Status = "Pending";
            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();
        }

        // VACCINATIONS & DYNAMIC BOOSTER TRACKING
        public async Task<List<VaccineCatalog>> GetVaccinesForSpeciesAsync(string species)
        {
            return await _context.VaccineCatalogs
                .Where(v => (v.TargetSpecies == species || v.TargetSpecies == "Both") && v.StockQuantity > 0)
                .ToListAsync();
        }

        public async Task<List<VaccineCatalog>> GetAllVaccinesAsync()
        {
            return await _context.VaccineCatalogs.AsNoTracking().ToListAsync();
        }

        public async Task<bool> AdministerVaccineAsync(VaccinationRecord record, int? appointmentId)
        {
            var vaccine = await _context.VaccineCatalogs.FindAsync(record.VaccineCatalogId);
            if (vaccine == null || vaccine.StockQuantity <= 0) return false;

            // Dynamic booster return date calculation
            record.NextBoosterDate = record.DateAdministered.AddDays(vaccine.BoosterIntervalDays);
            record.CreatedAt = DateTime.UtcNow;

            // Deduct 1 dose from remaining government vaccine stock
            vaccine.StockQuantity -= 1;

            if (appointmentId.HasValue)
            {
                var appt = await _context.Appointments.FindAsync(appointmentId.Value);
                if (appt != null) appt.Status = "Completed";
            }

            _context.VaccinationRecords.Add(record);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> GetTotalVaccinationsCountAsync()
        {
            return await _context.VaccinationRecords.CountAsync();
        }

        public async Task DeleteVaccinationRecordAsync(int id)
        {
            var record = await _context.VaccinationRecords.FindAsync(id);
            if (record != null)
            {
                var vaccine = await _context.VaccineCatalogs.FindAsync(record.VaccineCatalogId);
                if (vaccine != null)
                {
                    vaccine.StockQuantity += 1; // Restore the 1 deducted dose
                }
                _context.VaccinationRecords.Remove(record);
                await _context.SaveChangesAsync();
            }
        }
    }
}