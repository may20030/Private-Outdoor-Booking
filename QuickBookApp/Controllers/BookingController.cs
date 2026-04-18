using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuickBookApp.BookingDbContext;
using QuickBookApp.Models;
using QuickBookApp.Services;
using QuickBookApp.Services.Interfaces.ISpaceService;
using QuickBookApp.ViewModel;

namespace QuickBookApp.Controllers
{
    public class BookingController : Controller
    {
        //AppDbContext _dbContext = new AppDbContext();
        private readonly IBookingService _dbContext;
        private readonly IBookingHistoryService _historyService;
        private readonly ISpaceService _spaceService;

        public BookingController(
            IBookingService bookingService,
            IBookingHistoryService historyService,
            ISpaceService spaceService)
        {
            _dbContext = bookingService;
            _historyService = historyService;
            _spaceService = spaceService;
        }
        public IActionResult Index(string sort)
        {
            int? count = HttpContext.Session.GetInt32("VisitCount");
            count = count == null ? 0 : count + 1;
            HttpContext.Session.SetInt32("VisitCount", count.Value);

            ViewBag.Count = count.Value;
            var bookings = _dbContext.GetAll(); ;
            if (sort == "asc")
            {
                bookings = bookings.OrderBy(b => b.AppointmentDate).ToList();
            }
            else if (sort == "desc")
            {
                bookings = bookings.OrderByDescending(b => b.AppointmentDate).ToList();
            }
            ViewBag.Name = sort;
            ViewBag.N = "admin";

            return View(bookings);
        }
        [Authorize]
        public async Task<IActionResult> Create(int spaceId)
        {
            if (spaceId <= 0)
                return RedirectToAction("Index", "Space");

            var space = await _spaceService.GetByIdAsync(spaceId);
            ViewBag.SpaceName = space.Name;
            return View(new BookingViewModel
            {
                SpaceId = spaceId
            });
        }
        [HttpPost]
        public async Task<IActionResult> Create(BookingViewModel bookingVM)
        {
            if (!ModelState.IsValid)
                return View(bookingVM);

            if (bookingVM.SpaceId <= 0)
                return RedirectToAction("Index", "Space");

            var booking = new Booking
            {
                CustomerName = bookingVM.CustomerName,
                Phone = bookingVM.Phone,
                EventType = bookingVM.EventType,
                AppointmentDate = bookingVM.AppointmentDate,
                Duration = bookingVM.Duration,
                SpaceId = bookingVM.SpaceId
            };

            await _dbContext.AddAsync(booking);
            Response.Cookies.Append("StaffName", bookingVM.CustomerName);
            TempData["SuccessMessage"] = "Booking added successfully!";
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var booking = _dbContext.GetById(id);

            if (booking == null)
                return NotFound();

            var space = _spaceService.GetByIdAsync(booking.SpaceId).Result;

            ViewBag.SpaceName = space?.Name;

            var vm = new BookingViewModel
            {
                Id = booking.Id,
                CustomerName = booking.CustomerName,
                Phone = booking.Phone,
                EventType = booking.EventType,
                AppointmentDate = booking.AppointmentDate,
                Duration = booking.Duration,
                SpaceId = booking.SpaceId
            };

            return View(vm);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(BookingViewModel bookingVM)
        {
            if (!ModelState.IsValid)
                return View(bookingVM);

            var booking = new Booking
            {
                Id = bookingVM.Id,
                CustomerName = bookingVM.CustomerName,
                Phone = bookingVM.Phone,
                EventType = bookingVM.EventType,
                AppointmentDate = bookingVM.AppointmentDate,
                Duration = bookingVM.Duration,
                SpaceId = bookingVM.SpaceId
            };

            _dbContext.Update(booking);

            TempData["SuccessMessage"] = "Booking updated successfully!";
            return RedirectToAction("Index");
        }
        [HttpGet("Booking/Details/{id:int}")]
        public IActionResult Details(int id)
        {
            var booking = _dbContext.GetById(id);
            if (booking == null)
                return Content("Booking not found.");
            return View(booking);
        }
        [HttpPost]
        public IActionResult Delete(int id)
        {
            _dbContext.Delete(id);
            return RedirectToAction("Index");
        }
        [Route("Booking/Search/{name:minlength(3)}")]
        public IActionResult Search(string name)
        {
            ViewBag.name = name;
            var result = _dbContext.GetAll()
                .Where(b => b.CustomerName.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList(); 

            return View("Index", result); 
        }
        public IActionResult FullyBooked()
        {
            return View();
        }
        public IActionResult CheckServiceName(string EventType, DateTime appointmentDate)
        {
            var exists = _dbContext.IsServiceBooked(EventType, appointmentDate);

            if (exists)
                return Json("That service is already booked for this date.");

            return Json(true);
        }
        public IActionResult History()
        {
            var pastBookings = _historyService.GetPastBookings();
            return View(pastBookings);
        }
    }
}
