using System.ComponentModel.DataAnnotations;

namespace UniversityEventManagement.Models
{
    /// <summary>
    /// Attendance record marking whether a student was present at an event.
    /// </summary>
    public class Attendance
    {
        public int AttendanceId { get; set; }

        [Required]
        public int StudentId { get; set; }
        public User? Student { get; set; }

        [Required]
        public int EventId { get; set; }
        public Event? Event { get; set; }

        public bool IsPresent { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime AttendanceDate { get; set; } = DateTime.Now;
    }
}
