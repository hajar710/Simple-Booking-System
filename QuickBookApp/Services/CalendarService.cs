using Microsoft.EntityFrameworkCore;
using QuickBookApp.Context;
using QuickBookApp.Models;

namespace QuickBookApp.Services
{
    public class CalendarService : ICalendarService
    {
        private readonly BookingDBContext _context;

        public CalendarService(BookingDBContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<Booking>> GetWeeklySchedule(DateTime startDate)
        {
            var endDate = startDate.AddDays(7);

            return await _context.Bookings
                .Where(b => b.AppointmentDate >= startDate &&
                            b.AppointmentDate < endDate)
                .OrderBy(b => b.AppointmentDate)
                .ToListAsync();
        }
    }
}