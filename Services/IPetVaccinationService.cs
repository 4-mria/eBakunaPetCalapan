using eBakunaPetCalapan.Models;

namespace eBakunaPetCalapan.Services
{
    public interface IPetVaccinationService
    {
        // Pet CRUD & Search/Pagination
        Task<List<Pet>> GetPetsAsync(string searchTerm, int page, int pageSize);
        Task<int> GetTotalPetsAsync(string searchTerm);
        Task<Pet?> GetPetByIdAsync(int id);
        Task<Pet?> GetPetWithRecordsAsync(int id);
        Task<bool> PetCodeExistsAsync(string petCode, int? excludeId = null);
        Task CreatePetAsync(Pet pet);
        Task UpdatePetAsync(Pet pet);
        Task DeletePetAsync(int id);

        // Appointments & Queue Scheduling
        Task<List<Appointment>> GetAppointmentsAsync();
        Task<int> GetAppointmentCountByDateAsync(DateTime date);
        Task CreateAppointmentAsync(Appointment appointment);

        // Vaccination Administration & Dynamic Booster Logic
        Task<List<VaccineCatalog>> GetVaccinesForSpeciesAsync(string species);
        Task<List<VaccineCatalog>> GetAllVaccinesAsync();
        Task<bool> AdministerVaccineAsync(VaccinationRecord record, int? appointmentId);
        Task<int> GetTotalVaccinationsCountAsync();
        Task DeleteVaccinationRecordAsync(int id);
    }
}