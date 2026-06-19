using System.ComponentModel.DataAnnotations;

namespace UniversityEventManagement.Models
{
    /// <summary>
    /// Links a Student to an Event they have registered for.
    /// </summary>
    public class Registration
    {
        public int RegistrationId { get; set; }

        [Required]
        public int StudentId { get; set; }
        public User? Student { get; set; }

        [Required]
        public int EventId { get; set; }
        public Event? Event { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime RegistrationDate { get; set; } = DateTime.Now;
    }
}
