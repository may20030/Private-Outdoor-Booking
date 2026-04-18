using Microsoft.AspNetCore.Mvc;
using QuickBookApp.Validations;
using System.ComponentModel.DataAnnotations;

namespace QuickBookApp.ViewModel
{
    public class BookingViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Customer name is required.")]
        [MinLength(2)]
        public string CustomerName { get; set; }
        public string Phone { get; set; }

        [Required(ErrorMessage = "Service name is required.")]
        [Remote("CheckServiceName", "Booking", AdditionalFields = "AppointmentDate")]
        public string EventType { get; set; }

        [Required(ErrorMessage = "AppointmentDate is required.")]
        [FutureDate]
        public DateTime AppointmentDate { get; set; }
        public int Duration { get; set; }

        public int SpaceId { get; set; }
    }
}
