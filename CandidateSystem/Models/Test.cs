namespace CandidateSystem.Models
{
    public class Test
    {
        public int Id { get; set; }
        public string TestName { get; set; }
        public int CourseId { get; set; }
        public int DurationMinutes { get; set; }
        public int TotalQuestions { get; set; }
        public bool IsRandom { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public Course Course { get; set; }
        public List<TestQuestionMapping> QuestionMappings { get; set; }

    }
}
