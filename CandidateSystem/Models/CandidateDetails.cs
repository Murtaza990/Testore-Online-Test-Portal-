using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CandidateSystem.Models
{
    public class PersonalDetails
    {
        [Key]
        public int Id { get; set; }

        public int CandidateId { get; set; }
        [ForeignKey("CandidateId")]
        public virtual Candidate? Candidate { get; set; }

        [Required]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [Phone]
        public string Phone { get; set; }

        [Required]
        public string Address { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime DOB { get; set; }
    }

    public class EducationDetails
    {
        [Key]
        public int Id { get; set; }

        public int CandidateId { get; set; }
        [ForeignKey("CandidateId")]
        public virtual Candidate? Candidate { get; set; }

        [Required]
        public string Degree { get; set; }

        [Required]
        public string University { get; set; }

        [Required]
        public int PassingYear { get; set; }

        [Required]
        public double Percentage { get; set; }
    }

    public class WorkExperience
    {
        [Key]
        public int Id { get; set; }

        public int CandidateId { get; set; }
        [ForeignKey("CandidateId")]
        public virtual Candidate? Candidate { get; set; }

        [Required]
        public string CompanyName { get; set; }

        [Required]
        public string Role { get; set; }

        [Required]
        public int YearsOfExperience { get; set; }
    }
}
