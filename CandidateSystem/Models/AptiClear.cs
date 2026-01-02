using System.ComponentModel.DataAnnotations;

namespace CandidateSystem.Models
{
    // This table stores candidates who have passed the test (Transfer process)
    public class AptiClear
    {
        [Key]
        public int Id { get; set; }

        public int OriginalCandidateId { get; set; }
        
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Degree { get; set; }
        public int Score { get; set; }
        public DateTime ClearedDate { get; set; } = DateTime.Now;
    }
}
