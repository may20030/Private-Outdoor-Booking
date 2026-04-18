using System.ComponentModel.DataAnnotations;

namespace QuickBookApp.ViewModel.BookingVM
{
    public class BookingListVM
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        [Display(Name = "Service Name")]
        public string EventType { get; set; }
        public DateTime AppointmentDate { get; set; }
        public int Duration { get; set; }

        public string SpaceName { get; set; }
    }
}
