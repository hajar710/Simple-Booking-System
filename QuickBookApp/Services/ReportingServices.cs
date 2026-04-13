using QuickBookApp.Context;
using Microsoft.EntityFrameworkCore;

namespace QuickBookApp.Services
{
    public class ReportingService : IReportingService
    {
        private readonly BookingDBContext _context;

        public ReportingService(BookingDBContext context)
        {
            _context = context;
        }

        public async Task<int> GetTotalBookings()
        {
            return await _context.Bookings.CountAsync();
        }

        public async Task<int> GetTodayBookings()
        {
            return await _context.Bookings
                .CountAsync(b => b.AppointmentDate.Date == DateTime.Today);
        }

        public async Task<int> GetPastBookings()
        {
            return await _context.Bookings
                .CountAsync(b => b.AppointmentDate < DateTime.Now);
        }

        public async Task<Dictionary<string, int>> GetBookingsByService()
        {
            return await _context.Bookings
                .GroupBy(b => b.Service)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Count);
        }
    }
}
