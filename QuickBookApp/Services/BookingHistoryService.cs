using QuickBookApp.BookingDbContext;
using QuickBookApp.Models;

namespace QuickBookApp.Services
{
    public class BookingHistoryService : IBookingHistoryService
    {
        private readonly AppDbContext _context;

        public BookingHistoryService(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Booking> GetPastBookings()
        {
            return _context.Bookings
                .Where(b => b.AppointmentDate.Date < DateTime.Today)
                .OrderByDescending(b => b.AppointmentDate)
                .ToList();
        }
    }
}