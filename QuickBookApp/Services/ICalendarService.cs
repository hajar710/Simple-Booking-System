using Azure.Core;
using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileSystemGlobbing;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using QuickBookApp.Models;
using System.Buffers.Text;
using System.Timers;

namespace QuickBookApp.Services
{
    public interface ICalendarService
    {
        //A Calendar Service handles all business logic related to scheduling,
        //such as daily and weekly booking retrieval and time - based filtering.
        //It is placed in a service layer instead of a controller because it contains reusable business rules,
        //not HTTP logic.This separation keeps controllers clean and focused only on handling requests.
        //It follows the Single Responsibility Principle (SRP) by ensuring each class has one clear purpose.
        //It also supports Dependency Inversion by depending on abstractions rather than concrete implementations.
        Task<IEnumerable<Booking>> GetWeeklySchedule(DateTime startDate);
    }
}
