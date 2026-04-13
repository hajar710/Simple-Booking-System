using QuickBookApp.Models;

namespace QuickBookApp.Services
{
    public interface IBookingHistoryService
    {
        Task<IEnumerable<Booking>> GetPastBookings();
    }
}
