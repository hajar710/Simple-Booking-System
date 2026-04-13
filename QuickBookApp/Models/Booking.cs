using System.ComponentModel.DataAnnotations;

namespace QuickBookApp.Models
{
    public class Booking: BaseModel
    {
        [Required]
        [MinLength(2)]
        public string CustomerName { get; set; }
        public string Phone { get; set; }
        [Required]
        public string Service { get; set; }
        [Required]
        public DateTime AppointmentDate { get; set; }

        public Booking(string customer,string phone,string service ,DateTime appointment)
        {
            CustomerName = customer;
            Phone = phone;
            Service = service;
            AppointmentDate = appointment;
        }
        public Booking()
        {
        }
    }
}
