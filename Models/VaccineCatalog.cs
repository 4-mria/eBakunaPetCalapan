using System.ComponentModel.DataAnnotations;

namespace eBakunaPetCalapan.Models
{
    public class VaccineCatalog
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string VaccineName { get; set; } = string.Empty; // Anti-Rabies, 5-in-1, 4-in-1, Deworming

        [Required, StringLength(20)]
        public string TargetSpecies { get; set; } = "Both"; // Dog, Cat, Both

        [Required]
        public int BoosterIntervalDays { get; set; } // 365 = Rabies, 21 = 5-in-1/4-in-1, 90 = Deworming

        [Required]
        public int StockQuantity { get; set; }
    }
}