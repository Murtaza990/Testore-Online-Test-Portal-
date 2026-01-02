using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CandidateSystem.Models
{
    public class Candidate
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsTestCompleted { get; set; } = false;

        // Navigation Properties
        public virtual PersonalDetails? PersonalDetails { get; set; }
        public virtual EducationDetails? EducationDetails { get; set; }
        public virtual WorkExperience? WorkExperience { get; set; }

        // Assigned Test Course
        public int? AssignedCourseId { get; set; }
        [ForeignKey("AssignedCourseId")]
        public virtual Course? AssignedCourse { get; set; }
        public int? AssignedTestId { get; set; }
        [ForeignKey("AssignedTestId")]
        public virtual Test? AssignedTest { get; set; }

        // Multiple test results
        public virtual ICollection<TestResult> TestResults { get; set; } = new List<TestResult>();
    }
}
