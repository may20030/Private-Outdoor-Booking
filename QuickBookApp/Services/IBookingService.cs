using QuickBookApp.Models;

namespace QuickBookApp.Services
{
    public interface IBookingService
    {
        IEnumerable<Booking> GetAll();
        Booking GetById(int id);
        Task AddAsync(Booking booking);
        void Update(Booking booking);
        void Delete(int id);
        bool IsServiceBooked(string serviceName, DateTime date);
    }
}
