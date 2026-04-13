using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.EntityFrameworkCore;
using QuickBookApp.Context;
using QuickBookApp.Models;
using QuickBookApp.Services;
using QuickBookApp.ViewModel;
using System.Runtime.CompilerServices;

namespace QuickBookApp.Controllers
{

    public class BookingController : Controller
    {
        private readonly IBookingService _bookingService;
        private readonly IBookingHistoryService _bookingHistoryService;
        private readonly ICalendarService _calendarService;
        private readonly IBookingSearchService _bookingSearchService;
        private readonly IReportingService _reportingService;
        public BookingController(IBookingService bookingService, IBookingHistoryService bookingHistoryService , ICalendarService calendarService, IBookingSearchService bookingSearchService, IReportingService reportingService)
        {
            _bookingService = bookingService;
            _bookingHistoryService = bookingHistoryService;
            _calendarService = calendarService;
            _reportingService = reportingService;
            _bookingSearchService = bookingSearchService;
        }
        public async Task<IActionResult> Index(string? name, string? service, DateTime? date)
        {
            var result = await _bookingSearchService.Search(name, service, date);
            return View(result);
        }
        //public async Task<IActionResult> Index()
        //{
        //    var bookings = await _bookingService.GetAll();
        //    return View(bookings);
        //}
        public IActionResult New()
        {
            var staff= Request.Cookies["StaffName"];
            var vm = new BookingViewModel
            {
                CustomerName = staff
            };

            return View(vm);
        }
        [HttpPost]
        public async Task<IActionResult> New(BookingViewModel vm)
        {
            if (ModelState.IsValid)
            {
               await _bookingService.AddBooking(new Booking
                {
                    CustomerName = vm.CustomerName,
                    Phone = vm.Phone,
                    Service = vm.Service,
                    AppointmentDate = vm.AppointmentDate
                });
                Response.Cookies.Append("StaffName", vm.CustomerName);
                TempData["SuccessMessage"] = "Booking saved successfully!";
                return RedirectToAction("Index");
            }
            return View();
        }
        [HttpGet("Booking/Details/{id:int}")]
        public async Task<IActionResult> Details(int id)
        {
            var booking = await _bookingService.GetBooking(id); 
            if (booking == null)
            {
                return NotFound();
            }
            return View(booking);
        }
        public async Task<IActionResult> Delete(int id)
        {
            await _bookingService.Delete(id);
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Edit(int id)
        {
            var bookingToEdit = await _bookingService.GetBooking(id);
            if (bookingToEdit == null)
            {
                return NotFound();
            }
            var vm = new BookingViewModel
            {
                BookingId = bookingToEdit.Id,
                CustomerName = bookingToEdit.CustomerName,
                Phone = bookingToEdit.Phone,
                Service = bookingToEdit.Service,
                AppointmentDate = bookingToEdit.AppointmentDate
            };
            return View(vm);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(BookingViewModel updatedBooking)
        {
            var booking = await _bookingService.GetBooking(updatedBooking.BookingId);
            if (booking == null)
            {
                return NotFound();
            }
            await _bookingService.UpdateBooking(new Booking
            {
                Id = updatedBooking.BookingId,
                CustomerName = updatedBooking.CustomerName,
                Phone = updatedBooking.Phone,
                Service = updatedBooking.Service,
                AppointmentDate = updatedBooking.AppointmentDate
            });
            return RedirectToAction("Index");
        }
        public IActionResult FullyBooked()
        {
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> CheckServiceName(string service, DateTime appointmentDate)
        {
            var isServiceBooked = await _bookingService.IsServiceBooked(service, appointmentDate);

            if (isServiceBooked)
            {
                return Json($"The service '{service}' is already booked for this date.");
            }

            return Json(true);
        }

        public async Task<IActionResult> History()
        {
                var pastBookings = await _bookingHistoryService.GetPastBookings();
                return View(pastBookings);
        }

        
        public async Task<IActionResult> Week(DateTime? startDate)
        {
            var start = startDate ?? DateTime.Today;

            var bookings = await _calendarService.GetWeeklySchedule(start);

            return View(bookings);
        }
        //public async Task<IActionResult> Search(string? name, string? service, DateTime? date)
        //{
        //    var result = await _bookingSearchService.Search(name, service, date);
        //    return View(result);
        //}

        public async Task<IActionResult> Report()
        {
            var model = new ReportViewModel
            {
                TotalBookings = await _reportingService.GetTotalBookings(),
                TodayBookings = await _reportingService.GetTodayBookings(),
                PastBookings = await _reportingService.GetPastBookings(),
                BookingsByService = await _reportingService.GetBookingsByService()
            };

            return View(model);
        }
    }
}
