using System.ComponentModel.DataAnnotations;

namespace eBakunaPetCalapan.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        [Required]
        public int PetId { get; set; }

        [Required, DataType(DataType.Date)]
        [Display(Name = "Appointment Date")]
        public DateTime AppointmentDate { get; set; }

        [Required, StringLength(30)]
        [Display(Name = "Time Slot")]
        public string TimeSlot { get; set; } = "08:00 AM - 10:00 AM";

        [Required, StringLength(20)]
        public string Status { get; set; } = "Pending"; // Pending, Completed, Cancelled

        public DateTime CreatedAt { get; set; }
        public Pet? Pet { get; set; }
    }
}