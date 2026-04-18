using System.ComponentModel.DataAnnotations;

namespace QuickBookApp.ViewModel.BookingVM
{
    public class BookingEditVM
    {
        public int Id { get; set; }

        [Required]
        public string CustomerName { get; set; }

        public string Phone { get; set; }

        [Required]
        public DateTime AppointmentDate { get; set; }

        [Range(1, 24)]
        public int Duration { get; set; }

        [Required]

        public string EventType { get; set; }

        [Required]
        public int SpaceId { get; set; }
    }

}
