using System.ComponentModel.DataAnnotations;

namespace QuickBookApp.Models
{
    public class Booking : BaseEntity
    {
        [Required]
        public string CustomerName { get; set; }
        public string Phone { get; set; }
        [Required]
        public DateTime AppointmentDate { get; set; }
        [Range(1, 24)]
        public int Duration { get; set; }
        [Required]
        public string EventType { get; set; } 

        public int SpaceId { get; set; }

        public Space Space { get; set; }

    }
}
