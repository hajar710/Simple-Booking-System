using QuickBookApp.Models;

namespace QuickBookApp.Services
{
    public interface IBookingService
    {
        Task<IEnumerable<Booking>> GetAll();

        Task<Booking> GetBooking(int id);

        Task AddBooking(Booking booking);           
        Task UpdateBooking(Booking booking);

        Task Delete(int id);

        Task<bool> IsServiceBooked(string service, DateTime appointmentDate);
    }
}
