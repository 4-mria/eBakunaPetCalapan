using System.ComponentModel.DataAnnotations;

namespace eBakunaPetCalapan.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty; 

        [Required, StringLength(30)]
        public string Role { get; set; } = "Calapan Pet Owner"; 

        [Required, StringLength(100)]
        public string Barangay { get; set; } = string.Empty; 
        [Required, StringLength(200)]
        public string Address { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true; // Allows CityAdmin to activate/deactivate accounts
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Pet> Pets { get; set; } = new List<Pet>();
    }
}