namespace UniversityEventManagement.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalEvents { get; set; }
        public int TotalStudents { get; set; }
        public int TotalRegistrations { get; set; }
        public double AttendancePercentage { get; set; }

        // Chart data: monthly events for the current year.
        public List<string> MonthLabels { get; set; } = new();
        public List<int> MonthlyEventCounts { get; set; } = new();

        // Chart data: registrations per event (top events).
        public List<string> EventTitles { get; set; } = new();
        public List<int> RegistrationCounts { get; set; } = new();
    }
}
