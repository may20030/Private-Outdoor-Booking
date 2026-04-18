namespace QuickBookApp.ViewModel.BookingVM
{
    public class BookingDetailsVM
    {
        public int Id { get; set; }

        public string CustomerName { get; set; }
        public string Phone { get; set; }

        public string EventType { get; set; }

        public DateTime AppointmentDate { get; set; }
        public int Duration { get; set; }

        public string SpaceName { get; set; }
        public string SpaceLocation { get; set; }
    }
}
