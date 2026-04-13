using Microsoft.AspNetCore.Mvc;
using QuickBookApp.Validations;
using System.ComponentModel.DataAnnotations;

namespace QuickBookApp.ViewModel
{
    public class BookingViewModel
    {
        public int BookingId { get; set; }
        [Required]
        [MinLength(2)]
        public string CustomerName { get; set; }
        public string Phone { get; set; }
        [Required]
        [Remote("CheckServiceName", "Booking", AdditionalFields ="AppointmentDate")]
        public string Service { get; set; }
        [Required]
        [FutureDate]
        public DateTime AppointmentDate { get; set; }
    }
}
