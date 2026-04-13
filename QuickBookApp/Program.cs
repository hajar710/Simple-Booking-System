using Microsoft.EntityFrameworkCore;
using QuickBookApp.Context;
using QuickBookApp.Middleware;
using QuickBookApp.Services;

namespace QuickBookApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDistributedMemoryCache();

            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromSeconds(10);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });
            builder.Services.AddScoped<IBookingService, BookingService>();
            builder.Services.AddScoped<IBookingHistoryService, BookingHistoryService>();
            builder.Services.AddScoped<ICalendarService, CalendarService>();
            builder.Services.AddScoped<IBookingSearchService, BookingSearchService>();
            builder.Services.AddScoped<IReportingService, ReportingService>();
            builder.Services.AddDbContext<BookingDBContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("Connect")));
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseRouting();

            app.UseAuthorization();
            app.MapControllers();
            app.MapStaticAssets();
            //app.UseMiddleware<MaxBookingMiddleware>();
            app.UseMiddleware<LoggingMiddleware>();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
