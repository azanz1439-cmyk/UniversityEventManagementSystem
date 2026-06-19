using System.ComponentModel.DataAnnotations;

namespace UniversityEventManagement.Models
{
    /// <summary>
    /// A university event that students can register for and attend.
    /// </summary>
    public class Event
    {
        public int EventId { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required")]
        [StringLength(60)]
        public string Category { get; set; } = string.Empty;

        [Required(ErrorMessage = "Venue is required")]
        [StringLength(150)]
        public string Venue { get; set; } = string.Empty;

        [Required(ErrorMessage = "Event date is required")]
        [DataType(DataType.Date)]
        public DateTime EventDate { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Start time is required")]
        [DataType(DataType.Time)]
        public TimeSpan StartTime { get; set; }

        [Required(ErrorMessage = "End time is required")]
        [DataType(DataType.Time)]
        public TimeSpan EndTime { get; set; }

        [Required]
        [Range(1, 100000, ErrorMessage = "Capacity must be at least 1")]
        public int Capacity { get; set; } = 50;

        // "Upcoming", "Ongoing", "Completed", "Cancelled"
        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Upcoming";

        // FK to the Admin user that created the event.
        public int CreatedBy { get; set; }
        public User? Creator { get; set; }

        // Navigation properties
        public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
        public ICollection<Attendance> AttendanceRecords { get; set; } = new List<Attendance>();
        public ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();
    }
}
