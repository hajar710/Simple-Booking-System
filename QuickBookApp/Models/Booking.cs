namespace QuickBookApp.Models
{
    public class Booking
    {
        private int id = 0;
        public int BookingId { get; set; }
        public string CustomerName { get; set; }
        public string Phone { get; set; }
        public string Service { get; set; }
        public DateTime AppointmentDate { get; set; }

        public Booking(string customer,string phone,string service ,DateTime appointment)
        {
            BookingId = ++id;
            CustomerName = customer;
            Phone = phone;
            Service = service;
            AppointmentDate = appointment;
        }
    }
}
