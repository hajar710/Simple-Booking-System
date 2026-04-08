using Microsoft.AspNetCore.Mvc;
using QuickBookApp.Controllers;

namespace QuickBookApp.Middleware
{
    public class MaxBookingMiddleware
    {
        public readonly RequestDelegate _next;
        public MaxBookingMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            if (context.Request.Path.Equals("/Booking/new", StringComparison.OrdinalIgnoreCase))
            {
                var bookingCount = BookingController.bookings.Count(b=>b.AppointmentDate.Date==DateTime.Now.Date);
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
