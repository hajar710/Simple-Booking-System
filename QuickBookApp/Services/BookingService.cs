using Azure;
using QuickBookApp.Context;
using QuickBookApp.Models;
using Microsoft.EntityFrameworkCore;    
namespace QuickBookApp.Services
{
    public class BookingService : IBookingService
    {
        private readonly BookingDBContext _context;
        public BookingService(BookingDBContext AppDbcontext)
        {
            _context = AppDbcontext;
        }
       public async Task AddBooking(Booking bookingvm)
       {
                var booking = new Booking
                {
                    CustomerName = bookingvm.CustomerName,
                    Phone = bookingvm.Phone,
                    Service = bookingvm.Service,
                    AppointmentDate = bookingvm .AppointmentDate
                };
                await _context.Bookings.AddAsync(booking);
                await _context.SaveChangesAsync();            
        }

        public async Task Delete(int id)
        {
            var bookingToDelete = await _context.Bookings.FindAsync(id);
            if (bookingToDelete != null)
            {
                bookingToDelete.IsDeleted = true;
                _context.Bookings.Update(bookingToDelete);
                 await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Booking>> GetAll()
        {
            return await _context.Bookings.ToListAsync();
        }

        public async Task<Booking> GetBooking(int id)
        {
            return await _context.Bookings.FindAsync(id);
        }

        public async Task  UpdateBooking(Booking updatedBooking)
        {
            var booking = _context.Bookings.Find(updatedBooking.Id);
            if (booking == null)
            {
                return;
            }
            booking.CustomerName = updatedBooking.CustomerName;
            booking.Phone = updatedBooking.Phone;
            booking.Service = updatedBooking.Service;
            booking.AppointmentDate = updatedBooking.AppointmentDate;
            _context.Bookings.Update(booking);
            await _context.SaveChangesAsync();
        }
        public async Task<bool> IsServiceBooked(string service, DateTime appointmentDate)
        {
            return await _context.Bookings
                .AnyAsync(b =>
                    !b.IsDeleted &&
                    b.Service == service &&
                    b.AppointmentDate.Date == appointmentDate.Date);
        }
    }
}
