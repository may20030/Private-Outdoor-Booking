using System.ComponentModel.DataAnnotations;
using System.Security.AccessControl;

namespace QuickBookApp.Models
{
    public class Space:BaseEntity
    {

        [Required]
        public string Name { get; set; }

        [Required]
        public string Location { get; set; }

        [Range(0, 10000)]
        public decimal PricePerHour { get; set; }

        [Range(1, 1000)]
        public int Capacity { get; set; }

        [Required]
        public SpaceType Type { get; set; } 

        public List<Booking> Bookings { get; set; } = new List<Booking>();
        public List<SpaceImage> Images { get; set; } = new();
    }
}
