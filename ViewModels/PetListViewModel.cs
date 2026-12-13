using eBakunaPetCalapan.Models;

namespace eBakunaPetCalapan.ViewModels
{
    public class PetListViewModel
    {
        public List<Pet> Pets { get; set; } = new();
        public List<VaccineCatalog> Vaccines { get; set; } = new();
        public string SearchTerm { get; set; } = string.Empty;
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
        public int TotalPets { get; set; }
        public int TodayQueueCount { get; set; }
        public int TotalVaccinationsCount { get; set; }

        // Owner-specific metrics for CalapanPetOwner
        public int MyUpcomingAppointmentsCount { get; set; }
        public int MyCompletedVaccinationsCount { get; set; }
    }
}