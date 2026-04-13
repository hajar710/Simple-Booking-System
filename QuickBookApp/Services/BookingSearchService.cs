using Microsoft.EntityFrameworkCore;
using QuickBookApp.Context;
using QuickBookApp.Models;

namespace QuickBookApp.Services
{
    public class BookingSearchService : IBookingSearchService
    {
        private readonly BookingDBContext _context;

        public BookingSearchService(BookingDBContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Booking>> Search(string? name, string? service, DateTime? date)
        {
            var query = _context.Bookings.AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(b => b.CustomerName.Contains(name));
            }

            if (!string.IsNullOrWhiteSpace(service))
            {
                query = query.Where(b => b.Service.Contains(service));
            }

            if (date.HasValue)
            {
                query = query.Where(b => b.AppointmentDate.Date == date.Value.Date);
            }

            return await query
                .OrderBy(b => b.AppointmentDate)
                .ToListAsync();
        }
    }
}