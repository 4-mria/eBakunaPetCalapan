using System.ComponentModel.DataAnnotations;

namespace eBakunaPetCalapan.ViewModels
{
    public class PetFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Pet registry code is required.")]
        [StringLength(20)]
        [Display(Name = "Pet Registry Code")]
        public string PetCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Pet name is required.")]
        [StringLength(50)]
        [Display(Name = "Pet Name")]
        public string PetName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Species is required.")]
        public string Species { get; set; } = "Dog";

        [StringLength(50)]
        public string Breed { get; set; } = string.Empty;

        [Required(ErrorMessage = "Owner name is required.")]
        [StringLength(100)]
        [Display(Name = "Owner Full Name")]
        public string OwnerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Barangay is required.")]
        public string Barangay { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address is required.")]
        [StringLength(200)]
        public string Address { get; set; } = string.Empty;
    }
}