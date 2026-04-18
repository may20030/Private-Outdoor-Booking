using QuickBookApp.Models;
using QuickBookApp.Services;

namespace QuickBookApp.Middleware
{
    public class MaxBookingsMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IBookingService _bookingService;

        public MaxBookingsMiddleware(RequestDelegate next, IBookingService bookingService)
        {
            _next = next;
            _bookingService = bookingService;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            if (context.Request.Path.Value.Contains("/Booking/Create"))
            {
                var today = DateTime.Today;

                var count = _bookingService.GetAll()
                    .Count(b => b.AppointmentDate.Date == today);
                var ip = context.Connection.RemoteIpAddress?.ToString();


                if (count >= 2)
                {
                    if (!string.IsNullOrEmpty(ip))
                    {
                        Console.WriteLine($"[Booking Attempt] IP: {ip} tried to make a booking at {DateTime.Now}");
                        SmartIpBlockMiddleware.RegisterAttempt(ip);
                    }

                    context.Response.Redirect("/Booking/FullyBooked");
                    return;
                }
                Console.WriteLine(count);
            }
            Console.WriteLine("max...");
            await _next(context);
        }
    }
}
