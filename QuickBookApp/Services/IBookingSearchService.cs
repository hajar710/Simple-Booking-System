using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using QuickBookApp.Models;
using System.Buffers.Text;
using System.Numerics;
using static System.Net.WebRequestMethods;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace QuickBookApp.Services
{
    public interface IBookingSearchService
    {
      //The Search Service encapsulates business logic for filtering and retrieving bookings based on criteria
      //like name, service, and date.
      //It is placed in a service layer instead of a controller to keep controllers thin and focused only on
      //handling HTTP requests.
     //This separation makes the logic reusable, testable, and independent of the UI layer.
      //It best demonstrates the Single Responsibility Principle (SRP) by ensuring one class has one clear purpose.
        Task<IEnumerable<Booking>> Search(string? name, string? service, DateTime? date);
    }
}