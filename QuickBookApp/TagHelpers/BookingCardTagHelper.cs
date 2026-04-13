using Microsoft.AspNetCore.Razor.TagHelpers;
using QuickBookApp.Models;

namespace QuickBookApp.TagHelpers
{
    public class BookingCardTagHelper : TagHelper
    {
        public Booking Booking { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "div";
            output.Attributes.SetAttribute("class", "card h-100 shadow-sm border-0 transition-hover");

           
            var statusColor = "#6c5ce7"; 

            var cardContent = $@"
                <div class='card-body p-4'>
                    <div class='d-flex justify-content-between align-items-start mb-3'>
                        <span class='badge' style='background-color: {statusColor}22; color: {statusColor};'>
                            ID: #{Booking.Id}
                        </span>
                        <small class='text-muted'><i class='bi bi-calendar3'></i> {Booking.AppointmentDate:dd MMM yyyy}</small>
                    </div>

                    <h5 class='card-title fw-bold mb-1' style='color: #2d3436;'>Customer: {Booking.CustomerName}</h5>
                    <p class='text-primary mb-3' style='font-size: 0.9rem; font-weight: 500;'>
                        <i class='bi bi-gear-fill me-1'></i>Service: {Booking.Service}
                    </p>

                    <div class='mb-4' style='font-size: 0.9rem; color: #636e72;'>
                        <div class='mb-1'><i class='bi bi-telephone me-2'></i>Phone: {Booking.Phone}</div>
                    </div>

                    <div class='d-flex gap-2 mt-auto'>
                        <a href='/Booking/Details/{Booking.Id}' class='btn btn-light flex-grow-1' style='color: #636e72; border: 1px solid #dfe6e9;'>
                            Details
                        </a>
                        <a href='/Booking/Edit/{Booking.Id}' class='btn btn-soft-primary' style='background: #eef2ff; color: #4f46e5; border: none;'>
                            Edit
                        </a>
                        <a href='/Booking/Delete/{Booking.Id}' class='btn btn-soft-danger' style='background: #fff1f2; color: #e11d48; border: none;'>
                            Delete
                        </a>
                    </div>
                </div>";

            output.Content.SetHtmlContent(cardContent);
        }
    }
}