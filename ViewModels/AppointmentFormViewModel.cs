using System.ComponentModel.DataAnnotations;

namespace eBakunaPetCalapan.ViewModels
{
    public class AppointmentFormViewModel
    {
        [Required]
        [Display(Name = "Select Registered Pet")]
        public int PetId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Appointment Date")]
        public DateTime AppointmentDate { get; set; } = DateTime.Today;

        [Required]
        [Display(Name = "Time Slot")]
        public string TimeSlot { get; set; } = "08:00 AM - 10:00 AM";
    }
}