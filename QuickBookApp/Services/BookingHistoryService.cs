using QuickBookApp.Context;
using QuickBookApp.Models;
using Microsoft.EntityFrameworkCore;

namespace QuickBookApp.Services
{
    public class BookingHistoryService: IBookingHistoryService
    {
        private readonly BookingDBContext _context;

        public BookingHistoryService(BookingDBContext AppDBContext)
        {
            _context = AppDBContext;
        }

        public async Task<IEnumerable<Booking>> GetPastBookings()
        {
            var pastBookings = await _context.Bookings
                .Where(b => b.AppointmentDate < DateTime.Now)
                .OrderByDescending(b => b.AppointmentDate)
                .ToListAsync();
            return pastBookings;
        }
    }
}
