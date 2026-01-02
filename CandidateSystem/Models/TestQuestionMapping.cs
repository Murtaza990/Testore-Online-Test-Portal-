namespace CandidateSystem.Models
{
    public class TestQuestionMapping
    {
        public int Id { get; set; }
        public int TestId { get; set; }
        public int QuestionId { get; set; }

        public Test Test { get; set; }
        public TestQuestion Question { get; set; }
    }
}
