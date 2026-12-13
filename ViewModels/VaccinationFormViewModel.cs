using System.ComponentModel.DataAnnotations;

namespace eBakunaPetCalapan.ViewModels
{
    public class VaccinationFormViewModel
    {
        public int PetId { get; set; }
        public int? AppointmentId { get; set; }
        public string PetName { get; set; } = string.Empty;
        public string Species { get; set; } = string.Empty;
        public string OwnerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a vaccine or preventive treatment.")]
        [Display(Name = "Vaccine / Treatment")]
        public int VaccineCatalogId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Date Administered")]
        public DateTime DateAdministered { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Batch number is required.")]
        [StringLength(50)]
        [Display(Name = "Vaccine Batch Number")]
        public string BatchNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vaccinator name is required.")]
        [StringLength(100)]
        [Display(Name = "City Vet Staff / Vaccinator")]
        public string VaccinatorName { get; set; } = string.Empty;
    }
}