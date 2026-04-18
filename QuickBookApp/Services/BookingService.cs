using Microsoft.EntityFrameworkCore;
using QuickBookApp.BookingDbContext;
using QuickBookApp.Models;

namespace QuickBookApp.Services
{
    public class BookingService : IBookingService
    {
        private readonly AppDbContext _context;

        public BookingService(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Booking> GetAll()
        {
            return _context.Bookings
                .Include(b => b.Space)
                .ToList();
        }

        public Booking GetById(int id)
        {
            return _context.Bookings
                .Include(b => b.Space)
                .FirstOrDefault(b => b.Id == id);
        }

        public async Task AddAsync(Booking booking)
        {
            await _context.Bookings.AddAsync(booking);
            await _context.SaveChangesAsync();
        }

        public void Update(Booking booking)
        {
            _context.Bookings.Update(booking);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var booking = _context.Bookings.Find(id);
            if (booking != null)
            {
                booking.IsDeleted = true;
                _context.SaveChanges();
            }
        }
        public bool IsServiceBooked(string serviceName, DateTime date)
        {
            return _context.Bookings
                .Any(b => b.EventType == serviceName &&
                          b.AppointmentDate.Date == date.Date);
        }
    }
}
