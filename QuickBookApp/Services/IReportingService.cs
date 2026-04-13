namespace QuickBookApp.Services
{
    public interface IReportingService
    {
        // This service generates booking analytics and summary reports (totals, trends, and grouped data) for the admin dashboard.
        // It is a service because it contains business logic and data aggregation, not request/response handling like a controller.
        // It keeps reporting logic separated from UI concerns, making the system cleaner and easier to maintain.
        // It best demonstrates the Single Responsibility Principle (SRP) from SOLID.
        Task<int> GetTotalBookings();
        Task<int> GetTodayBookings();
        Task<int> GetPastBookings();
        Task<Dictionary<string, int>> GetBookingsByService();
    }
}
