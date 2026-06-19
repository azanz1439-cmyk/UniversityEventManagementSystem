namespace UniversityEventManagement.Models.ViewModels
{
    /// <summary>One row in the mark-attendance grid for an event.</summary>
    public class AttendanceRowViewModel
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string StudentEmail { get; set; } = string.Empty;
        public int? AttendanceId { get; set; }
        public bool IsPresent { get; set; }
    }

    public class MarkAttendanceViewModel
    {
        public int EventId { get; set; }
        public string EventTitle { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public List<AttendanceRowViewModel> Students { get; set; } = new();
    }

    public class FeedbackReportRowViewModel
    {
        public int EventId { get; set; }
        public string EventTitle { get; set; } = string.Empty;
        public int FeedbackCount { get; set; }
        public double AverageRating { get; set; }
    }
}
