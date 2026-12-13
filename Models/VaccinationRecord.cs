using System.ComponentModel.DataAnnotations;

namespace eBakunaPetCalapan.Models
{
    public class VaccinationRecord
    {
        public int Id { get; set; }

        [Required]
        public int PetId { get; set; }

        [Required]
        public int VaccineCatalogId { get; set; }

        [Required, DataType(DataType.Date)]
        [Display(Name = "Date Administered")]
        public DateTime DateAdministered { get; set; }

        [Required, DataType(DataType.Date)]
        [Display(Name = "Next Booster Return Date")]
        public DateTime NextBoosterDate { get; set; } // Auto-calculated

        [Required, StringLength(50)]
        [Display(Name = "Batch Number")]
        public string BatchNumber { get; set; } = string.Empty;

        [Required, StringLength(100)]
        [Display(Name = "Administered By (City Vet Staff)")]
        public string VaccinatorName { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public Pet? Pet { get; set; }
        public VaccineCatalog? VaccineCatalog { get; set; }
    }
}