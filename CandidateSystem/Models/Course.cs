using System.ComponentModel.DataAnnotations;

namespace CandidateSystem.Models
{
    public class Course
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } // e.g., "Maths", "English"
    }
}
