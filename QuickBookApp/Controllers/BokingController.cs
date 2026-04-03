using Microsoft.AspNetCore.Mvc;
using QuickBookApp.Models;

namespace QuickBookApp.Controllers
{
    public class BokingController : Controller
    {
        private static List<Booking> bookings = new();
        public IActionResult Index()
        {
            return View();
        }
    }
}
