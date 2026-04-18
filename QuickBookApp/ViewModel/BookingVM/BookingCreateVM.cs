using QuickBookApp.Validations;
using System.ComponentModel.DataAnnotations;

namespace QuickBookApp.ViewModel.BookingVM
{
    public class BookingCreateVM
    {
        [Required]
        [MinLength(2)]
        public string CustomerName { get; set; }

        public string Phone { get; set; }

        [Required]
        [FutureDate]
        public DateTime AppointmentDate { get; set; }

        [Range(1, 24)]
        public int Duration { get; set; }

        [Required]
        [Display(Name = "Service Name")]
        public string EventType { get; set; }

        [Required]
        public int SpaceId { get; set; }
    }
}
