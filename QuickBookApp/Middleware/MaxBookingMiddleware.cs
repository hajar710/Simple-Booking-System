using Microsoft.EntityFrameworkCore;
using QuickBookApp.Context;

namespace QuickBookApp.Middleware
{
    public class MaxBookingMiddleware
    {
        private readonly RequestDelegate _next;

        public MaxBookingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, BookingDBContext db)
        {
            if (context.Request.Path.Equals("/Booking/New", StringComparison.OrdinalIgnoreCase))
            {
                var today = DateTime.Today;

                var bookingCount = await db.Bookings
                    .CountAsync(b => b.AppointmentDate.Date == today);

                if (bookingCount >= 20)
                {
                    context.Response.Redirect("/Booking/FullyBooked");
                    return;
                }
            }

            await _next(context);
        }
    }
}