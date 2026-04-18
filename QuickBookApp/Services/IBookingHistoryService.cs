using QuickBookApp.Models;

namespace QuickBookApp.Services
{
    public interface IBookingHistoryService
    {
        IEnumerable<Booking> GetPastBookings();
    }
}
