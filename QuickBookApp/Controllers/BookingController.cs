using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Operations;
using QuickBookApp.Models;

namespace QuickBookApp.Controllers
{
    public class BookingController : Controller
    {
        private static List<Booking> bookings = new();
        public IActionResult Index()
        {
            return View(bookings);
        }
        public IActionResult New()
        {
            return View();
        }
        [HttpPost]
        public IActionResult New(Booking booking)
        {
            Booking newBooking = new Booking(booking.CustomerName,booking.Phone, booking.Service, booking.AppointmentDate);
            bookings.Add(newBooking);   
            return RedirectToAction("Index");
        }
        public IActionResult Details(int id)
        {
            var booking = bookings.FirstOrDefault(b => b.BookingId == id);
            if (booking == null)
            {
                return Content("Booking not found");
            }
            return View(booking);
        }
        public IActionResult Delete(int id)
        {
            var bookingToDelete = bookings.FirstOrDefault(b => b.BookingId == id);
            if (bookingToDelete != null)
            {
                bookings.Remove(bookingToDelete);
            }
            return RedirectToAction("Index");
        }
        public IActionResult Edit(int id)
        {
            var bookingToEdit = bookings.FirstOrDefault(b => b.BookingId == id);
            if (bookingToEdit == null)
            {
                return Content("Booking not found");
            }
       
                return View(bookingToEdit);
        }
        [HttpPost]
        public IActionResult Edit(Booking updatedBooking)
        {
            var booking = bookings.FirstOrDefault(b => b.BookingId == updatedBooking.BookingId);
            if (booking == null)
            {
                return NotFound();
            }
            booking.CustomerName = updatedBooking.CustomerName;
            booking.Phone = updatedBooking.Phone;
            booking.Service = updatedBooking.Service;
            booking.AppointmentDate = updatedBooking.AppointmentDate;

            return RedirectToAction("Index"); 
        }
    }
}
