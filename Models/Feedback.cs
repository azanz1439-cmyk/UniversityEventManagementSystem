using System.ComponentModel.DataAnnotations;

namespace UniversityEventManagement.Models
{
    /// <summary>
    /// Feedback and rating left by a student for an event.
    /// </summary>
    public class Feedback
    {
        public int FeedbackId { get; set; }

        [Required]
        public int StudentId { get; set; }
        public User? Student { get; set; }

        [Required]
        public int EventId { get; set; }
        public Event? Event { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
        public int Rating { get; set; }

        [StringLength(1000)]
        public string? Comments { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime SubmittedDate { get; set; } = DateTime.Now;
    }
}
