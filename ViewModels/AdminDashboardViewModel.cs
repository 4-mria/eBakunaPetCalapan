using eBakunaPetCalapan.Models;

namespace eBakunaPetCalapan.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalPets { get; set; }
        public int TotalVaccinations { get; set; }
        public int TodayQueueCount { get; set; }
        public int ActiveUsersCount { get; set; }

        // Chart.js Barangay Vaccination Data
        public List<string> BarangayLabels { get; set; } = new();
        public List<int> BarangayVaccinationCounts { get; set; } = new();

        // Low-Stock Vaccine Alerts (< 50 doses) & Full Inventory
        public List<VaccineCatalog> LowStockVaccines { get; set; } = new();
        public List<VaccineCatalog> AllVaccines { get; set; } = new();

        // Account Management Directory
        public List<User> Users { get; set; } = new();
    }
}