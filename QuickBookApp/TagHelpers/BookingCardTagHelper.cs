using Microsoft.AspNetCore.Razor.TagHelpers;
using QuickBookApp.Models;

namespace QuickBookApp.TagHelpers
{
    public class BookingCardTagHelper:TagHelper
    {
        public Booking Booking { get; set; }


        public override void Process(TagHelperContext context, TagHelperOutput output)
        { 
            output.TagName = "div";
            output.Attributes.SetAttribute("class", "card mb-3");
            var cardContent = $@"
                <div class='card-body'>
                 <h4 class='card-title'>Booking ID: {Booking.BookingId}</h4>
               <h5 >customer Name: {Booking.CustomerName}</h5>
               <h5 >Service: {Booking.Service}</h5>  
               <h5 >Phone: {Booking.Phone}</h5>
               <h5 >Appointment Date:{Booking.AppointmentDate: dd,MM, yyyy} </h5>
                   <a href='/Booking/Edit/{Booking.BookingId}' class='btn btn-primary'>Edit</a>
                 <a href='/Booking/Delete/{Booking.BookingId}' class='btn btn-danger'>Delete</a>
                  <a href='/Booking/Details/{Booking.BookingId}' class='btn btn-success'>Details</a>
                   </div>
                        ";
            output.Content.SetHtmlContent(cardContent);
        }
    }
}
