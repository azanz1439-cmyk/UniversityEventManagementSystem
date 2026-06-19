using System.ComponentModel.DataAnnotations;

namespace UniversityEventManagement.Models
{
    /// <summary>
    /// Represents an application user. A user is either an Admin or a Student
    /// (the value stored in <see cref="Role"/>).
    /// </summary>
    public class User
    {
        public int UserId { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        // Stores a hashed password, never plain text.
        [Required]
        public string Password { get; set; } = string.Empty;

        // "Admin" or "Student".
        [Required]
        [StringLength(20)]
        public string Role { get; set; } = "Student";

        // Navigation properties
        public ICollection<Event> CreatedEvents { get; set; } = new List<Event>();
        public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
        public ICollection<Attendance> AttendanceRecords { get; set; } = new List<Attendance>();
        public ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();
    }
}
