using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CandidateSystem.Models
{
    public class TestQuestion
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string QuestionText { get; set; }

        [Required]
        public string OptionA { get; set; }

        [Required]
        public string OptionB { get; set; }

        [Required]
        public string OptionC { get; set; }

        [Required]
        public string OptionD { get; set; }

        [Required]
        public string CorrectOption { get; set; } // e.g., "A", "B", "C", "D"

        public int Marks { get; set; } = 1;
        public int TestDurationSeconds { get; set; } = 60; // ✅ ye add kiya

        // Foreign Key
        public int? CourseId { get; set; }
        [ForeignKey("CourseId")]
        public virtual Course? Course { get; set; }
    }

    public class TestResult
    {
        [Key]
        public int Id { get; set; }

        public int CandidateId { get; set; }
        [ForeignKey("CandidateId")]
        public virtual Candidate Candidate { get; set; }

        public int? TestId { get; set; } // nullable
        [ForeignKey("TestId")]
        public virtual Test? Test { get; set; }

        public int TotalQuestions { get; set; }   // total number of questions in the test
        public int CorrectAnswers { get; set; }   // correct answers count

        public int Score { get; set; }            // marks obtained
        public int TotalMarks { get; set; }       // ✅ sum of marks of all questions

        public string Status { get; set; }        // "Pass" or "Fail"
        public DateTime TestDate { get; set; } = DateTime.Now;
    }

    // Stores temporary answers during the test to handle "auto-save"
    public class CandidateResponse
    {
        [Key]
        public int Id { get; set; }

        public int CandidateId { get; set; }
        public int QuestionId { get; set; }

        public string SelectedOption { get; set; }

        public bool IsCorrect { get; set; }       // ✅ REQUIRED
        public int MarksObtained { get; set; }    // ✅ OPTIONAL BUT BEST
    }

}
