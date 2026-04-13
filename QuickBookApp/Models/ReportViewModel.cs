namespace QuickBookApp.Models
{
    public class ReportViewModel
    {
        public int TotalBookings { get; set; }
        public int TodayBookings { get; set; }
        public int PastBookings { get; set; }
        public Dictionary<string, int> BookingsByService { get; set; }=new Dictionary<string, int>();
    }
}
