using System.ComponentModel.DataAnnotations;

namespace eBakunaPetCalapan.Models
{
    public class Pet
    {
        public int Id { get; set; }

        public int? OwnerId { get; set; }
        public User? Owner { get; set; }

        [Required, StringLength(20)]
        [Display(Name = "Pet Registry Code")]
        public string PetCode { get; set; } = string.Empty;

        [Required, StringLength(50)]
        [Display(Name = "Pet Name")]
        public string PetName { get; set; } = string.Empty;

        [Required, StringLength(20)]
        public string Species { get; set; } = "Dog";

        [StringLength(50)]
        public string Breed { get; set; } = string.Empty;

        [Required, StringLength(100)]
        [Display(Name = "Owner Full Name")]
        public string OwnerName { get; set; } = string.Empty;

        [Required, StringLength(11)]
        public string Barangay { get; set; } = string.Empty;

        [Required, StringLength(200)]
        public string Address { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public ICollection<VaccinationRecord> VaccinationRecords { get; set; } = new List<VaccinationRecord>();
    }
}